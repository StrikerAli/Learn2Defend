using Azure;
using BHW.Common.AdminModels;
using BHW.Common.DTO.PostMarkDTO;
using BHW.Common.Enum;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Data.Migrations;
using BHW.QueryResource.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BHW.Server.Utility
{
    public class ScheduleServices : BackgroundService
    {
        private static Timer _timer;
        private static IConfiguration _config;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceScopeFactory _scopeFactory;
        private static bool _isJobInProgress = false;
        private static object _lock = new object();
        public ScheduleServices(IConfiguration config, IServiceScopeFactory scopeFactory)
        {
            _config = config;
            _scopeFactory = scopeFactory;
            _unitOfWork = scopeFactory.CreateScope().ServiceProvider.GetRequiredService<IUnitOfWork>();
        }


        public async void SendEmail(object obj)
        {
                if (_isJobInProgress)
                {
                    return;
                }
                _isJobInProgress = true;
                try
                {
                    List<UserEmailDTO> userEmailList = new();
                    List<DeliveryStatus> deliveryStatuses = new();
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var jobList = _unitOfWork.BackgroundJobRepository.GetAll(x => x.IsSend == false && x.IsDeleted == false).ToList();
                        foreach (var job in jobList)
                        {
                            DateTime date = DateTime.Now;
                            DateTime jobDate = job.StartDate;
                            if (jobDate.Year == date.Year && jobDate.Month == date.Month && jobDate.Day == date.Day && jobDate.Hour == date.Hour && jobDate.Minute == date.Minute)
                            {
                                switch (job.ModuleType)
                                {
                                    case (int)ModuleType.QuizModule:
                                        var quizRecords = _unitOfWork.QuizRecordRepository.GetAll(x => x.QuizUniqueId == job.CampaignUniqueId);
                                        foreach (var emp in quizRecords)
                                        {
                                            UserEmailDTO emailDTO = new() { Email = emp.EmployeeEmail, TemplateString = emp.EmailTemplate };
                                            userEmailList.Add(emailDTO);
                                        }
                                        if (userEmailList.Any())
                                        {
                                            var emailResponse = await EmailServices.SendBulkEmailsByPostmark(_config, userEmailList, "Quiz Link");

                                            for (int i = 0; i < emailResponse.Count; i++)
                                            {
                                                DeliveryStatus deliveryStatus = new()
                                                {
                                                    Subject = "Quiz Link",
                                                    MessageId = emailResponse[i].MessageID,
                                                    SentAt = DateTime.UtcNow.ToString(),
                                                    Status = emailResponse[i].Message,
                                                    CampaignId = job.CampaignUniqueId,
                                                    Email = userEmailList[i].Email
                                                };
                                                deliveryStatuses.Add(deliveryStatus);
                                            }
                                            var delivery = await _unitOfWork.EmailDeliveryStatusRepository.AddMultiple(deliveryStatuses);
                                        }
                                        break;
                                    case (int)ModuleType.TrainingModule:
                                        var courseRecords = _unitOfWork.TrainingRecordRepository.GetAll(x => x.CourseUniqueId == job.CampaignUniqueId);
                                        foreach (var emp in courseRecords)
                                        {
                                        UserEmailDTO emailDTO = new() { Email = emp.EmployeeEmail, TemplateString = emp.EmailTemplate };
                                        userEmailList.Add(emailDTO);
                                        }
                                    if (userEmailList.Any())
                                    {
                                        var emailResponse = await EmailServices.SendBulkEmailsByPostmark(_config, userEmailList, "Training Link");

                                        for (int i = 0; i < emailResponse.Count; i++)
                                        {
                                            DeliveryStatus deliveryStatus = new()
                                            {
                                                Subject = "Training Link",
                                                MessageId = emailResponse[i].MessageID,
                                                SentAt = DateTime.UtcNow.ToString(),
                                                Status = emailResponse[i].Message,
                                                CampaignId = job.CampaignUniqueId,
                                                Email = userEmailList[i].Email
                                            };
                                            deliveryStatuses.Add(deliveryStatus);
                                        }
                                        var delivery = await _unitOfWork.EmailDeliveryStatusRepository.AddMultiple(deliveryStatuses);
                                    }
                                    break;
                                    case (int)ModuleType.PhishingModule:
                                        var phishing = _unitOfWork.AdminPhishingRepository.GetAll().FirstOrDefault(x => x.PhishingUniqueId == job.CampaignUniqueId);
                                        var template = _unitOfWork.EmailTemplateRepository.GetAll().FirstOrDefault(x => x.CategoryId == phishing.CategoryId);
                                        var phishingRecords = _unitOfWork.PhishingRecordRepository.GetAll(x => x.PhishingUniqueId == job.CampaignUniqueId);
                                        foreach (var emp in phishingRecords)
                                        {
                                            string templateString = template.TemplateString.Replace("[link]", emp.Link);
                                        UserEmailDTO emailDTO = new() { Email = emp.EmployeeEmail, TemplateString = templateString };
                                        userEmailList.Add(emailDTO);
                                        templateString = string.Empty;
                                        }
                                    if (userEmailList.Any())
                                    {
                                        var emailResponse = await EmailServices.SendBulkEmailsByPostmark(_config, userEmailList, "Phishing Link");

                                        for (int i = 0; i < emailResponse.Count; i++)
                                        {
                                            DeliveryStatus deliveryStatus = new()
                                            {
                                                Subject = "Phishing Link",
                                                MessageId = emailResponse[i].MessageID,
                                                SentAt = DateTime.UtcNow.ToString(),
                                                Status = emailResponse[i].Message,
                                                CampaignId = job.CampaignUniqueId,
                                                Email = userEmailList[i].Email
                                            };
                                            deliveryStatuses.Add(deliveryStatus);
                                        }
                                        var delivery = await _unitOfWork.EmailDeliveryStatusRepository.AddMultiple(deliveryStatuses);
                                    }
                                    break;
                                    default:
                                        break;
                                }
                                job.IsSend = true;
                               await  _unitOfWork.BackgroundJobRepository.Update(job);
                            }
                        }
                    }
                }
                catch (Exception ex)
                { 
                
                }
                finally
                {
                    _isJobInProgress = false;
                }
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _timer = new Timer(SendEmail, null, System.TimeSpan.Zero, System.TimeSpan.FromSeconds(55));
            return Task.CompletedTask;
        }
    }
}
