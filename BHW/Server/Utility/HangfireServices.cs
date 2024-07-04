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
        public static string GenerateCronExpression(DateTime startDate, CampaignFrequency scheduleType, bool isSchedule, string days)
        {
            string businessDays = isSchedule ? days : "Mon,Tue,Wed,Thu,Fri";
            int hours = startDate.Hour;
            int minutes = startDate.Minute;
            string cronExpression = string.Format("{0} {1} {2} {3} {4}",
              minutes,
              hours,
              scheduleType switch
              {
                  CampaignFrequency.OneTime => startDate.Day.ToString("d"),
                  CampaignFrequency.Weekly => "*",
                  CampaignFrequency.BiWeekly => "*/15",
                  CampaignFrequency.Monthly => startDate.Day.ToString("d"),
                  CampaignFrequency.Querterly => startDate.Month.ToString("d"),
              },
              scheduleType switch
              {
                  CampaignFrequency.OneTime => startDate.Month.ToString("d"),
                  CampaignFrequency.Weekly => "*",
                  CampaignFrequency.BiWeekly => "*",
                  CampaignFrequency.Monthly => "*",
                  CampaignFrequency.Querterly => "*/3",
              },
               scheduleType switch
               {
                   CampaignFrequency.OneTime => "?",
                   CampaignFrequency.Weekly => (int)startDate.DayOfWeek,
                   CampaignFrequency.BiWeekly => "*",
                   CampaignFrequency.Monthly => "*",
                   CampaignFrequency.Querterly => "*",
               }
             );
            return cronExpression;
        }
        public bool ScheduleCampaign(int campaignId, ModuleType moduleType, CampaignFrequency frequency, DateTime fromDate, bool isSchdule, string days)
        {
            bool response = false;
            //check campaign day within business days 
            string scheduleDay = fromDate.ToString("ddd");
            if (isSchdule)
            {
                bool isThatDay = true;
                int dayCount = 1;
                while (isThatDay)
                {
                    isThatDay = days.Contains(scheduleDay);
                    if (isThatDay)
                    {
                        isThatDay = false;
                    }
                    else
                    {
                        scheduleDay = fromDate.AddDays(dayCount).ToString("ddd");
                    }
                    dayCount++;
                }
            }
            string cronExp = GenerateCronExpression(fromDate, frequency, isSchdule, days);
            try
            {
                switch (moduleType)
                {
                    case ModuleType.PhishingModule:
                        _recurringJobManager.AddOrUpdate(campaignId.ToString(), () => SchedulePhishingCampagin(campaignId), cronExp);
                        response = true;
                        break;
                    case ModuleType.TrainingModule:
                        _recurringJobManager.AddOrUpdate(campaignId.ToString(), () => SendTrainingCampagin(campaignId), cronExp);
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
        public bool SchduleOneTimeCampaign(int campaignId, ModuleType moduleType, DateTime fromDate, bool isSchdule, string days, CampaignFrequency frequency)
        {
            bool response = false;
            try
            {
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
            //Initialize Objects and properties 
            List<EmailTemplate> templates = new();
            //Get campaign, all users and phishing categories from database. 
            var campaign = await _unitOfWork.PhishingCampaignRepository.GetById(id);
            var history = await _unitOfWork.PhishingHistoryRepository.GetAll(x => x.CampaignRowId == campaign.RowId.ToString());
            var campaignHistory = history.ToList();
            int dayCount = 1;
            if (campaignHistory is not null && campaignHistory.Any())
            {
                //Get template based on Template Id in case of 0 we will return all templates.
                switch (campaign.TemplateId)
                {
                    case 0:
                        templates.AddRange(await _unitOfWork.EmailTemplateRepository.GetAll());
                        break;
                    default:
                        templates.Add(await _unitOfWork.EmailTemplateRepository.GetById(campaign.TemplateId));
                        break;
                }
                if (campaign.OverDays > 0 && campaign.IsSchedule)
                {
                    //check campaign day within business days
                    var today = DateTime.UtcNow;
                    string scheduleDay = today.ToString("ddd");
                    bool isThatDay = true;
                    int day = 1;
                    while (isThatDay)
                    {
                        isThatDay = campaign.BusinessDays.Contains(scheduleDay);
                        if (isThatDay)
                        {
                            var users = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == campaignHistory.FirstOrDefault().RowId.ToString());
                            // This foreach loop firstly set random template and secondly send email to user and set Deliverd as true status of user and update user report.
                            foreach (var user in users.ToList())
                            {
                                Random random = new Random();
                                var randomIndex = templates.Count() > 1 ? random.Next(0, users.ToList().Count) : 0;
                                var template = templates[randomIndex].TemplateString;
                                template = template.Replace("{link}", user.AnchorLink);
                                EmailServices.SendEmail(_config, template, user.Email, templates[randomIndex].Subject);
                                var report = await _unitOfWork.UserPhishingReportRepository.GetById(user.Id);
                                if (report is not null)
                                {
                                    report.Deliverd = true;
                                    await _unitOfWork.UserPhishingReportRepository.Update(report);
                                }
                            }
                            isThatDay = false;
                        }
                        else
                        {
                            var jobId = Hangfire.BackgroundJob.Schedule(() => ScheduleCampaginHistory(campaignHistory.FirstOrDefault().Id, campaign.TemplateId, campaign.BusinessDays), DateTime.UtcNow.AddDays(1));
                            dayCount = 2;
                        }
                        day++;
                    }
                    foreach (var item in campaignHistory.Skip(0))
                    {
                        var jobId = Hangfire.BackgroundJob.Schedule(() => ScheduleCampaginHistory(item.Id, campaign.TemplateId, campaign.BusinessDays), DateTime.UtcNow.AddDays(dayCount));
                        dayCount++;
                    }
                }
                else
                {
                    //check campaign day within business days
                    var today = DateTime.UtcNow;
                    string scheduleDay = today.ToString("ddd");
                    bool isThatDay = true;
                    int day = 1;
                    while (isThatDay)
                    {
                        isThatDay = campaign.BusinessDays.Contains(scheduleDay);
                        if (isThatDay)
                        {
                            var users = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == campaignHistory.FirstOrDefault().RowId.ToString());
                            // This foreach loop firstly set random template and secondly send email to user and set Deliverd as true status of user and update user report.
                            foreach (var user in users.ToList())
                            {
                                Random random = new Random();
                                var randomIndex = templates.Count() > 1 ? random.Next(0, users.ToList().Count) : 0;
                                var template = templates[randomIndex].TemplateString;
                                template = template.Replace("{link}", user.AnchorLink);
                                EmailServices.SendEmail(_config, template, user.Email, templates[randomIndex].Subject);
                                var report = await _unitOfWork.UserPhishingReportRepository.GetById(user.Id);
                                if (report is not null)
                                {
                                    report.Deliverd = true;
                                    await _unitOfWork.UserPhishingReportRepository.Update(report);
                                }
                            }
                            isThatDay = false;
                        }
                        else
                        {
                            var jobId = Hangfire.BackgroundJob.Schedule(() => ScheduleCampaginHistory(campaignHistory.FirstOrDefault().Id, campaign.TemplateId, campaign.BusinessDays), DateTime.UtcNow.AddDays(1));
                        }
                        day++;
                    }
                }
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
        public async void ScheduleCampaginHistory(long id, int templateId, string bussinesDays)
        {
            //Initialize Objects and properties 
            List<EmailTemplate> templates = new();
            var campaignHsitory = await _unitOfWork.PhishingHistoryRepository.GetById(id);
            //check campaign day within business days
            var today = DateTime.UtcNow;
            string scheduleDay = today.ToString("ddd");
            bool isThatDay = true;
            int day = 1;
            while (isThatDay)
            {
                isThatDay = bussinesDays.Contains(scheduleDay);
                if (isThatDay)
                {
                    //Get template based on Template Id in case of 0 we will return all templates.
                    switch (templateId)
                    {
                        case 0:
                            templates.AddRange(await _unitOfWork.EmailTemplateRepository.GetAll());
                            break;
                        default:
                            templates.Add(await _unitOfWork.EmailTemplateRepository.GetById(templateId));
                            break;
                    }
                    var users = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == campaignHsitory.RowId.ToString());
                    // This foreach loop firstly set random template and secondly send email to user and set Deliverd as true status of user and update user report.
                    foreach (var user in users.ToList())
                    {
                        Random random = new Random();
                        var randomIndex = templates.Count() > 1 ? random.Next(0, users.ToList().Count) : 0;
                        var template = templates[randomIndex].TemplateString;
                        template = template.Replace("{link}", user.AnchorLink);
                        EmailServices.SendEmail(_config, template, user.Email, templates[randomIndex].Subject);
                        var report = await _unitOfWork.UserPhishingReportRepository.GetById(user.Id);
                        if (report is not null)
                        {
                            report.Deliverd = true;
                            await _unitOfWork.UserPhishingReportRepository.Update(report);
                        }
                    }
                    isThatDay = false;
                }
                else
                {
                    var jobId = Hangfire.BackgroundJob.Schedule(() => ScheduleCampaginHistory(id, templateId,bussinesDays), DateTime.UtcNow.AddDays(1));
                }
                day++;
            }
        }
    }
}
