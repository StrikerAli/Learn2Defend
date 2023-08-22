using BHW.Common.Enum;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Data.Migrations;
using System.Text;

namespace BHW.Server.Utility
{
    public class NotificationJob : BackgroundService
    {
        private static Timer _timer;
        private static IConfiguration _config;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceScopeFactory _scopeFactory;
        private static bool _isJobInProgress = false;
        private static object _lock = new object();
        public NotificationJob(IConfiguration config, IServiceScopeFactory scopeFactory)
        {
            _config = config;
            _scopeFactory = scopeFactory;
            _unitOfWork = scopeFactory.CreateScope().ServiceProvider.GetRequiredService<IUnitOfWork>();
        }


        public async void SendNotification(object obj)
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
                        var jobList = _unitOfWork.AdminNotificationRepository.GetAll(x => x.IsSend == false && x.IsDeleted == false).ToList();
                        if (jobList != null && jobList.Count > 0)
                        {
                            foreach (var job in jobList)
                            {
                                DateTime date = DateTime.Now;
                                DateTime jobDate = job.EndDate;
                                DateTime createdDate = (DateTime)job.DateCreated;
                                int remainingDays = Math.Abs(jobDate.Day - date.Day);
                                int totalHalfDays = Math.Abs((createdDate.Day - jobDate.Day) / 2);
                                if ((remainingDays == totalHalfDays && job.NotifyTypeId == (int)NotifyTypeEnum.BeforeDueDate) || (jobDate < date && job.NotifyTypeId == (int)NotifyTypeEnum.AfterDueDate) && !string.IsNullOrEmpty(job.CampaignUniqueId))
                                {
                                    switch (job.CampaignType)
                                    {
                                        case (int)ModuleType.QuizModule:
                                            var quizRecords = _unitOfWork.QuizRecordRepository.GetAll(x => x.QuizUniqueId == job.CampaignUniqueId).ToList();
                                            if (quizRecords != null && quizRecords.Count > 0)
                                            {
                                                foreach (var emp in quizRecords)
                                                {
                                                    StringBuilder campaignNames = new StringBuilder();
                                                    int totalCampaigns = default;
                                                    var activeCampaigns = _unitOfWork.UserActiveCampaignRepository.GetAll(x => x.UserEmail == emp.EmployeeEmail).ToList();
                                                    if (activeCampaigns != null && activeCampaigns.Count > 0)
                                                    {
                                                        activeCampaigns.ForEach(x =>
                                                        {
                                                            campaignNames.Append(x.AssignmentName);
                                                            campaignNames.Append(",");
                                                        });
                                                        totalCampaigns = activeCampaigns.Count;
                                                    }
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{days_overdue}", remainingDays.ToString());
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{pastdue_assignment_list_count}", totalCampaigns.ToString());
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{assignment_list}", campaignNames.ToString());
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{training_campaign_days_remaining}", remainingDays.ToString());
                                                    EmailServices.SendEmail(_config, emp.EmailTemplate, emp.EmployeeEmail, "Quiz Campaign Reminder");
                                                }
                                            }
                                            break;
                                        case (int)ModuleType.TrainingModule:
                                            var courseRecords = _unitOfWork.TrainingRecordRepository.GetAll(x => x.CourseUniqueId == job.CampaignUniqueId).ToList();
                                            if (courseRecords != null && courseRecords.Count > 0)
                                            {
                                                foreach (var emp in courseRecords)
                                                {
                                                    StringBuilder campaignNames = new StringBuilder();
                                                    int totalCampaigns = default;
                                                    var activeCampaigns = _unitOfWork.UserActiveCampaignRepository.GetAll(x => x.UserEmail == emp.EmployeeEmail).ToList();
                                                    if (activeCampaigns != null && activeCampaigns.Count > 0)
                                                    {
                                                        activeCampaigns.ForEach(x =>
                                                        {
                                                            campaignNames.Append(x.AssignmentName);
                                                            campaignNames.Append(",");
                                                        });
                                                        totalCampaigns = activeCampaigns.Count;
                                                    }
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{days_overdue}", remainingDays.ToString());
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{pastdue_assignment_list_count}", totalCampaigns.ToString());
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{assignment_list}", campaignNames.ToString());
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{training_campaign_days_remaining}", remainingDays.ToString());
                                                    EmailServices.SendEmail(_config, emp.EmailTemplate, emp.EmployeeEmail, "Training Campaign Reminder");
                                                }
                                            }
                                            break;
                                        case (int)ModuleType.PhishingModule:
                                            var phishing = _unitOfWork.AdminPhishingRepository.GetAll().FirstOrDefault(x => x.PhishingUniqueId == job.CampaignUniqueId);
                                            var template = _unitOfWork.EmailTemplateRepository.GetAll().FirstOrDefault(x => x.CategoryId == phishing.CategoryId);
                                            var phishingRecords = _unitOfWork.PhishingRecordRepository.GetAll(x => x.PhishingUniqueId == job.CampaignUniqueId).ToList();
                                            if (phishingRecords != null && phishingRecords.Count > 0)
                                            {
                                                foreach (var emp in phishingRecords)
                                                {
                                                    StringBuilder campaignNames = new StringBuilder();
                                                    int totalCampaigns = default;
                                                    var activeCampaigns = _unitOfWork.UserActiveCampaignRepository.GetAll(x => x.UserEmail == emp.EmployeeEmail).ToList();
                                                    if (activeCampaigns != null && activeCampaigns.Count > 0)
                                                    {
                                                        activeCampaigns.ForEach(x =>
                                                        {
                                                            campaignNames.Append(x.AssignmentName);
                                                            campaignNames.Append(",");
                                                        });
                                                        totalCampaigns = activeCampaigns.Count;
                                                    }
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{days_overdue}", remainingDays.ToString());
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{pastdue_assignment_list_count}", totalCampaigns.ToString());
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{assignment_list}", campaignNames.ToString());
                                                    emp.EmailTemplate = emp.EmailTemplate.Replace("{training_campaign_days_remaining}", remainingDays.ToString());
                                                    EmailServices.SendEmail(_config, emp.EmailTemplate, emp.EmployeeEmail, "Phishing Campaign Reminder");
                                                }
                                            }
                                            break;
                                        default:
                                            break;
                                    }
                                    job.IsSend = true;
                                    _unitOfWork.AdminNotificationRepository.Update(job);
                                }
                            }
                        }
                    }
                }
                finally
                {
                    _isJobInProgress = false;
                }
            }
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _timer = new Timer(SendNotification, null, System.TimeSpan.Zero, System.TimeSpan.FromHours(12));
            return Task.CompletedTask;
        }
    }
}
