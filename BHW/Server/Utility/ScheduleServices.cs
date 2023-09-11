using BHW.Common.Enum;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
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
            lock (_lock)
            {
                if (_isJobInProgress)
                {
                    return;
                }
                _isJobInProgress = true;
                try
                {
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
                                            EmailServices.SendEmail(_config, emp.Link, emp.EmployeeEmail, "Quiz Link");
                                        }
                                        break;
                                    case (int)ModuleType.TrainingModule:
                                        var courseRecords = _unitOfWork.TrainingRecordRepository.GetAll(x => x.CourseUniqueId == job.CampaignUniqueId);
                                        foreach (var emp in courseRecords)
                                        {
                                            EmailServices.SendEmail(_config, emp.Link, emp.EmployeeEmail, "Training Link");
                                        }
                                        break;
                                    case (int)ModuleType.PhishingModule:
                                        var phishing = _unitOfWork.AdminPhishingRepository.GetAll().FirstOrDefault(x => x.PhishingUniqueId == job.CampaignUniqueId);
                                        var template = _unitOfWork.EmailTemplateRepository.GetAll().FirstOrDefault(x => x.CategoryId == phishing.CategoryId);
                                        var phishingRecords = _unitOfWork.PhishingRecordRepository.GetAll(x => x.PhishingUniqueId == job.CampaignUniqueId);
                                        foreach (var emp in phishingRecords)
                                        {
                                            string templateString = template.TemplateString.Replace("[link]", emp.Link);
                                            EmailServices.SendEmail(_config, templateString, emp.EmployeeEmail, template.Subject);
                                            templateString = string.Empty;
                                        }
                                        break;
                                    default:
                                        break;
                                }
                                job.IsSend = true;
                                _unitOfWork.BackgroundJobRepository.Update(job);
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
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _timer = new Timer(SendEmail, null, System.TimeSpan.Zero, System.TimeSpan.FromSeconds(55));
            return Task.CompletedTask;
        }
    }
}
