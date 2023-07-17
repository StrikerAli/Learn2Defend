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
        public ScheduleServices(IConfiguration config, IServiceScopeFactory scopeFactory)
        {
            _config = config;
            _unitOfWork = scopeFactory.CreateScope().ServiceProvider.GetRequiredService<IUnitOfWork>();  
        }


        public void SendEmail(object obj)
        {
            var jobList = _unitOfWork.BackgroundJobRepository.GetAll(x => x.IsSend == false).ToList();
            foreach (var job in jobList)
            {
                DateTime date = DateTime.Now;   
                DateTime jobDate =job.StartDate;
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
                            job.IsSend = true;
                            _unitOfWork.BackgroundJobRepository.Update(job);
                            break;
                        case (int)ModuleType.TrainingModule:
                            var courseRecords = _unitOfWork.TrainingRecordRepository.GetAll(x => x.CourseUniqueId == job.CampaignUniqueId);
                            foreach (var emp in courseRecords)
                            {
                                EmailServices.SendEmail(_config, emp.Link, emp.EmployeeEmail, "Training Link");
                            }
                            job.IsSend = true;
                            _unitOfWork.BackgroundJobRepository.Update(job);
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
                            job.IsSend = true;
                            _unitOfWork.BackgroundJobRepository.Update(job);
                            break;
                        default:
                            break;
                    }
                } 
            }
            //EmailServices.SendEmail(_config, "Testing background service", "thecodetime0101@gmail.com", "Background Service");
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _timer = new Timer(SendEmail, null, System.TimeSpan.Zero, System.TimeSpan.FromSeconds(30));
            return Task.CompletedTask;
        }
    }
}
