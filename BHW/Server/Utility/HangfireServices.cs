using BHW.Client.Pages.Admin;
using BHW.Common.Enum;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Data.Migrations;
using BHW.QueryResource.APIUrls;
using BHW.QueryResource.Common;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System.Globalization;
using System.Linq.Dynamic.Core;
using VimeoDotNet.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BHW.Server.Utility
{
    public class HangfireServices
    {
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IRecurringJobManager _recurringJobManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        public HangfireServices(
            IBackgroundJobClient backgroundJobClient,
            IRecurringJobManager recurringJobManager,
            IUnitOfWork unitOfWork,
            IConfiguration config)
        {
            _backgroundJobClient = backgroundJobClient;
            _recurringJobManager = recurringJobManager;
            _unitOfWork = unitOfWork;
            _config = config;
        }

        public void ScheduleBiWeeklyJob(int campaignId, ModuleType moduleType, DateTime startDate)
        {
            // Schedule the first job on the specified start date
            ScheduleNextBiWeeklyJob(campaignId, moduleType, startDate);
        }

        private void ScheduleNextBiWeeklyJob(int campaignId, ModuleType moduleType, DateTime nextRunDate)
        {
            // Schedule the job in Hangfire for the specified date by referencing a separate method
            Hangfire.BackgroundJob.Schedule(() => RunBiWeeklyJob(campaignId, moduleType, nextRunDate), nextRunDate);
        }

        public void RunBiWeeklyJob(int campaignId, ModuleType moduleType, DateTime runDate)
        {
            // Define the action based on the module type and schedule as a Hangfire job
            switch (moduleType)
            {
                case ModuleType.PhishingModule:
                    Hangfire.BackgroundJob.Enqueue(() => SchedulePhishingCampagin(campaignId));
                    break;
                case ModuleType.TrainingModule:
                    Hangfire.BackgroundJob.Enqueue(() => SendTrainingCampagin(campaignId));
                    break;
                default:
                    throw new InvalidOperationException("Invalid module type");
            }

            // Calculate the next run date, 14 days later
            DateTime followingRunDate = runDate.AddDays(14);

            // Recursively schedule the next instance as a Hangfire scheduled job
            Hangfire.BackgroundJob.Schedule(() => RunBiWeeklyJob(campaignId, moduleType, followingRunDate), followingRunDate);
        }



        public static string GenerateCronExpression(DateTime startDate, CampaignFrequency scheduleType, bool isSchedule, string days)
        {
            string businessDays = isSchedule ? days : "Mon,Tue,Wed,Thu,Fri";
            int hours = startDate.Hour;
            int minutes = startDate.Minute;

            // Determine the week of the year (using the ISO 8601 standard) for biweekly calculations
            int weekOfYear = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(startDate, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            bool isEvenWeek = weekOfYear % 2 == 0;

            // Generate cron expression
            string cronExpression = string.Format("{0} {1} {2} {3} {4}",
                minutes,
                hours,
                scheduleType switch
                {
                    CampaignFrequency.OneTime => startDate.Day.ToString(),
                    CampaignFrequency.Weekly => "*",
                    CampaignFrequency.BiWeekly => isEvenWeek ? "1/14" : "8/14", // Run biweekly on either week 1 or 2 of each 14-day cycle
                    CampaignFrequency.Monthly => startDate.Day.ToString(),
                    CampaignFrequency.Querterly => startDate.Day.ToString(),
                    _ => "*"
                },
                scheduleType switch
                {
                    CampaignFrequency.OneTime => startDate.Month.ToString(),
                    CampaignFrequency.Weekly => "*",
                    CampaignFrequency.BiWeekly => "*", // Every 14 days in a 2-week interval
                    CampaignFrequency.Monthly => "*",
                    CampaignFrequency.Querterly => "*/3", // Runs every 3 months
                    _ => "*"
                },
                scheduleType switch
                {
                    CampaignFrequency.OneTime => "?",
                    CampaignFrequency.Weekly => (int)startDate.DayOfWeek, // Specific day of the week for Weekly
                    CampaignFrequency.BiWeekly => (int)startDate.DayOfWeek, // Specific day of the week for biweekly
                    CampaignFrequency.Monthly => "*",
                    CampaignFrequency.Querterly => "*",
                    _ => "*"
                }
            );

            return cronExpression;
        }


        public bool ScheduleCampaign(int campaignId, ModuleType moduleType, CampaignFrequency frequency, DateTime fromDate, bool isSchedule, string days)
        {
            bool response = false;
            string scheduleDay = fromDate.ToString("ddd");

            // Check if the selected campaign day falls within business days
            if (isSchedule && !days.Contains(scheduleDay))
            {
                // Find the next day in `days` list that aligns with `scheduleDay`
                while (!days.Contains(scheduleDay))
                {
                    fromDate = fromDate.AddDays(1);
                    scheduleDay = fromDate.ToString("ddd");
                }
            }

            // Generate cron expression based on adjusted `fromDate`
            string cronExp = GenerateCronExpression(fromDate, frequency, isSchedule, days);

            try
            {
                switch (moduleType)
                {
                    case ModuleType.PhishingModule:
                        Hangfire.BackgroundJob.Enqueue(() => SchedulePhishingCampagin(campaignId));
                        _recurringJobManager.AddOrUpdate(campaignId.ToString(), () => SchedulePhishingCampagin(campaignId), cronExp);
                        response = true;
                        break;
                    case ModuleType.TrainingModule:
                        Hangfire.BackgroundJob.Enqueue(() => SendTrainingCampagin(campaignId));
                        _recurringJobManager.AddOrUpdate(campaignId.ToString(), () => SendTrainingCampagin(campaignId), cronExp);
                        response = true;
                        break;
                    default:
                        response = false;
                        break;
                }
            }
            catch (Exception)
            {
                response = false;
            }

            return response;
        }

        public bool SchduleOneTimeCampaign(int campaignId, ModuleType moduleType, DateTime fromDate, bool isSchdule, string days, CampaignFrequency frequency)
        {
            bool response = false;
            try
            {
                //set the time of fromDate to now time + 10 minutes
                fromDate = fromDate.AddMinutes(10);

                switch (moduleType)
                {
                    case ModuleType.PhishingModule:
                        // _recurringJobManager.AddOrUpdate(campaignId.ToString(), () => SchedulePhishingCampagin(campaignId), cronExp);
                        Hangfire.BackgroundJob.Schedule(() => SchedulePhishingCampagin(campaignId), fromDate);
                        response = true;
                        break;
                    case ModuleType.TrainingModule:
                        Hangfire.BackgroundJob.Schedule(() => SendTrainingCampagin(campaignId), fromDate);
                        response = true;
                        break;
                    default:
                        response = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                response = false;
            }
            return response;
        }
        public bool ScheduleTrainingCampaign(long id,DateTime startDate)
        {
            bool response = false;
            try
            {
                var jobId = Hangfire.BackgroundJob.Schedule(() => SendTrainingCampagin(id), startDate.AddMinutes(10));
                response = true;
            }
            catch (Exception ex)
            {

            }
            return response;
        }
        public bool ScheduleTrainingNotificiations(long campaignId, long notifyTemplateId, DateTime startDate)
        {
            bool response = false;
            try
            {
                var jobId = Hangfire.BackgroundJob.Schedule(() => SendTrainingNotifications(campaignId, notifyTemplateId), startDate.AddMinutes(10));
                response = true;
            }
            catch (Exception ex)
            {

            }
            return response;
        }
        public async Task SchedulePhishingCampagin(int id)
        {
            List<EmailTemplate> templates = new();

            // Get campaign from the database
            var campaign = await _unitOfWork.PhishingCampaignRepository.GetById(id);
            if (campaign == null)
            {
                throw new InvalidOperationException($"No campaign found with id {id}");
            }

            // Get campaign history
            var history = await _unitOfWork.PhishingHistoryRepository.GetAll(x => x.CampaignRowId == campaign.RowId.ToString());
            var campaignHistory = history?.Cast<PhishingCampaignHistory>().ToList() ?? new List<PhishingCampaignHistory>();
            if (!campaignHistory.Any())
            {
                throw new InvalidOperationException($"No campaign history found for campaign id {campaign.RowId}");
            }

            // Fetch templates based on TemplateId
            switch (campaign.TemplateId)
            {
                case 0:
                    templates.AddRange(await _unitOfWork.EmailTemplateRepository.GetAll());
                    break;
                default:
                    var template = await _unitOfWork.EmailTemplateRepository.GetById(campaign.TemplateId);
                    if (template != null)
                    {
                        templates.Add(template);
                    }
                    else
                    {
                        throw new InvalidOperationException($"No template found with id {campaign.TemplateId}");
                    }
                    break;
            }

            if (!templates.Any())
            {
                throw new InvalidOperationException("No email templates available.");
            }

            // Function to send emails to users
            async Task SendEmailsToUsers(List<UserPhishingReport> users)
            {
                foreach (var user in users)
                {
                    var random = new Random();
                    var randomIndex = templates.Count > 1 ? random.Next(0, templates.Count) : 0;
                    var selectedTemplate = templates[randomIndex];
                    var templateContent = selectedTemplate.TemplateString.Replace("{link}", user.AnchorLink);

                    EmailServices.SendEmail(_config, templateContent, user.Email, selectedTemplate.Subject);

                    var report = await _unitOfWork.UserPhishingReportRepository.GetById(user.Id);
                    if (report == null)
                    {
                        throw new InvalidOperationException($"No report found for user id {user.Id}");
                    }
                    report.Deliverd = true;
                    await _unitOfWork.UserPhishingReportRepository.Update(report);
                }
            }

            if (!campaign.IsSchedule)
            {
                // Send emails immediately to all users if scheduling is disabled
                var users = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == campaignHistory.FirstOrDefault().RowId.ToString());
                if (users != null && users.Any())
                {
                    await SendEmailsToUsers(users.ToList());
                }
                return;
            }

            // Scheduling logic without timezone conversion
            DateTime utcNow = DateTime.UtcNow;
            string todayDay = utcNow.ToString("ddd", CultureInfo.InvariantCulture);
            TimeSpan fromTime = TimeSpan.Parse(campaign.FromTime);
            TimeSpan toTime = TimeSpan.Parse(campaign.ToTime);

            if (campaign.BusinessDays.Contains(todayDay) && utcNow.TimeOfDay >= fromTime && utcNow.TimeOfDay <= toTime)
            {
                // Send emails immediately if within business hours
                var users = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == campaignHistory.FirstOrDefault().RowId.ToString());
                if (users != null && users.Any())
                {
                    await SendEmailsToUsers(users.ToList());
                }
            }
            else if (campaign.BusinessDays.Contains(todayDay) && utcNow.TimeOfDay < fromTime)
            {
                // Schedule for later today within business hours
                var random = new Random();
                int randomMinutes = random.Next((int)(toTime - fromTime).TotalMinutes);
                DateTime scheduledTime = utcNow.Date + fromTime.Add(TimeSpan.FromMinutes(randomMinutes));

                Hangfire.BackgroundJob.Schedule(() => SchedulePhishingCampagin(id), scheduledTime.ToUniversalTime());
            }
            else
            {
                // Find the next business day
                DateTime nextBusinessDay = utcNow.AddDays(1);
                while (!campaign.BusinessDays.Contains(nextBusinessDay.ToString("ddd", CultureInfo.InvariantCulture)))
                {
                    nextBusinessDay = nextBusinessDay.AddDays(1);
                }

                // Schedule within next business day's hours
                var random = new Random();
                int randomMinutes = random.Next((int)(toTime - fromTime).TotalMinutes);
                DateTime scheduledTime = nextBusinessDay.Date + fromTime.Add(TimeSpan.FromMinutes(randomMinutes));

                Hangfire.BackgroundJob.Schedule(() => SchedulePhishingCampagin(id), scheduledTime.ToUniversalTime());
            }
        }




        public async Task ScheduleCampaginHistory(long id, int templateId, string businessDays)
        {
            // Initialize objects and properties
            List<EmailTemplate> templates = new();
            var campaignHistory = await _unitOfWork.PhishingHistoryRepository.GetById(id);
            if (campaignHistory == null)
            {
                throw new InvalidOperationException($"No campaign history found with id {id}");
            }

            // Check campaign day within business days
            var today = DateTime.UtcNow;
            string scheduleDay = today.ToString("ddd");
            bool isThatDay = businessDays.Contains(scheduleDay);
            int day = 1;

            // Get templates based on TemplateId
            switch (templateId)
            {
                case 0:
                    templates.AddRange(await _unitOfWork.EmailTemplateRepository.GetAll());
                    break;
                default:
                    var template = await _unitOfWork.EmailTemplateRepository.GetById(templateId);
                    if (template != null)
                    {
                        templates.Add(template);
                    }
                    else
                    {
                        throw new InvalidOperationException($"No template found with id {templateId}");
                    }
                    break;
            }

            if (!templates.Any())
            {
                throw new InvalidOperationException("No email templates available.");
            }

            // Function to send emails to users
            async Task SendEmailsToUsers(List<UserPhishingReport> users)
            {
                foreach (var user in users)
                {
                    Random random = new();
                    var randomIndex = templates.Count > 1 ? random.Next(0, templates.Count) : 0;
                    var template = templates[randomIndex].TemplateString.Replace("{link}", user.AnchorLink);

                    EmailServices.SendEmail(_config, template, user.Email, templates[randomIndex].Subject);

                    var report = await _unitOfWork.UserPhishingReportRepository.GetById(user.Id);
                    if (report != null)
                    {
                        report.Deliverd = true;
                        await _unitOfWork.UserPhishingReportRepository.Update(report);
                    }
                }
            }
            //Dont send emails if today is not a scheduled business day
            if (!isThatDay)
            {
                Hangfire.BackgroundJob.Schedule(() => ScheduleCampaginHistory(id, templateId, businessDays), DateTime.UtcNow.AddDays(1));
            }

            // Send emails if today is a scheduled business day
            while (isThatDay)
            {
                var users = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == campaignHistory.RowId.ToString());
                if (users != null && users.Any())
                {
                    await SendEmailsToUsers(users.ToList());
                }

                isThatDay = false;  // Stop the loop after emails are sent
            }


        }



        public async void SendTrainingCampagin(long id)
        {
            try
            {
              var campaign = await _unitOfWork.TrainingCampaignV2Repositiry.GetById(id);
                if (campaign == null) 
                {
                  var users = await _unitOfWork.UserTrainingReportRepositiry.GetAll(x=> x.CampaignRowId == campaign.RowId.ToString());
                    if (users != null && users.Any())
                    {
                        foreach (var user in users.ToList())
                        {
                            EmailServices.SendEmail(_config, user.TemplateString, user.Email, "welcome to Training Campaigns");
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        public async void SendTrainingNotifications(long campaignId, long notifyTemplateId)
        {
            try
            {
                var notifyType = await _unitOfWork.NotifyTypeRepository.GetById(notifyTemplateId);
                if (notifyType is not null)
                {
                    var campaign = await _unitOfWork.TrainingCampaignV2Repositiry.GetByIdWithNavigations(campaignId);
                    var userTrainingReports = await _unitOfWork.UserTrainingReportRepositiry.GetAll(x => x.CampaignRowId == campaign.RowId.ToString());
                    var campaignNotify = campaign.CampaignNotifications;
                    if (campaignNotify is not null)
                    {
                        string notifyTemplate = string.Empty;
                        long templateId = campaignNotify.IsUser ? campaignNotify.UserNotifyTemplateId :
                                                campaignNotify.IsManager ? campaignNotify.ManagerNotifyTemplateId :
                                                campaignNotify.IsAdmin ? campaignNotify.AdminNotifyTemplateId : 0;
                        if (campaignNotify.IsUser)
                        {
                            var templateobj = await _unitOfWork.EmailTemplateRepository.GetById(templateId);
                            notifyTemplate = templateobj.TemplateString;
                            foreach (var user in userTrainingReports.ToList())
                            {
                                notifyTemplate = notifyTemplate.Replace("{assignment_list}", user.CampaignLink);
                                EmailServices.SendEmail(_config, notifyTemplate, user.Email, "Welcome Training Campaigns");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
