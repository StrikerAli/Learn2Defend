using BHW.Common.Enum;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.QueryResource.APIUrls;
using Hangfire;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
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
		public static string GenerateCronExpression(DateTime startDate, CampaignFrequency scheduleType,bool isSchedule, string days)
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
			  businessDays
			 );
			return cronExpression;
		}
		public bool ScheduleCampaign(int campaignId, ModuleType moduleType, CampaignFrequency frequency, DateTime fromDate, bool isSchdule,string days)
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
			string cronExp = GenerateCronExpression(fromDate, frequency,isSchdule,days);
			try
			{
				switch (moduleType)
				{
					case ModuleType.PhishingModule:
						_recurringJobManager.AddOrUpdate(campaignId.ToString(), () => SchedulePhishingCampagin(campaignId), cronExp);
						response = true;
						break;
					case ModuleType.TrainingModule:
						_recurringJobManager.AddOrUpdate(campaignId.ToString(), () => ScheduleTrainingCampagin(campaignId), cronExp);
						response = true;
						break;
					case ModuleType.QuizModule:
						_recurringJobManager.AddOrUpdate(campaignId.ToString(), () => ScheduleQuizCampagin(campaignId), cronExp);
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
                        fromDate = fromDate.AddDays(dayCount);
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
						// _recurringJobManager.AddOrUpdate(campaignId.ToString(), () => SchedulePhishingCampagin(campaignId), cronExp);
						var jobId = _backgroundJobClient.Schedule(() => SchedulePhishingCampagin(campaignId), fromDate);
                        response = true;
                        break;
                    case ModuleType.TrainingModule:
                        _recurringJobManager.AddOrUpdate(campaignId.ToString(), () => ScheduleTrainingCampagin(campaignId), cronExp);
                        response = true;
                        break;
                    case ModuleType.QuizModule:
                        _recurringJobManager.AddOrUpdate(campaignId.ToString(), () => ScheduleQuizCampagin(campaignId), cronExp);
                        response = true;
                        break;
                    default:
                        response = false;
                        break;
                }
            }
            catch (Exception ex)
			{
			  response= false;
			}
			return response;
		}
		public async Task SchedulePhishingCampagin(int id)
		{
            //Initialize Objects and properties 
            List<EmailTemplate> templates = new();
			//Get campaign, all users and phishing categories from data base. 
            var campaign = await _unitOfWork.PhishingCampaignRepository.GetById(id);
            var users = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.Deliverd == false && x.CampaignId.Equals(campaign.RowId.ToString()));
			var phishingCategories = await _unitOfWork.PhishingCategoryRepository.GetAll();
            if (campaign is not null)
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
                //Update the overdays of phishing campaign and again schedule for next round.
                if (campaign.Frequency != CampaignFrequency.OneTime)
                {
					DateTime scheduleDate = DateTime.UtcNow;
                    for (int i = 1; i <= campaign.OverDays; i++)
                    {
                        scheduleDate.AddDays(i);
                        SchduleOneTimeCampaign((int)campaign.Id, ModuleType.PhishingModule, scheduleDate, campaign.IsSchedule, campaign.BusinessDays,campaign.Frequency);                        
                    }
                    //campaign.OverDaysStatus = campaign.OverDaysStatus + 1;
                    //await _unitOfWork.PhishingCampaignRepository.Update(campaign);
                    //               ScheduleCampaign((int)campaign.Id, ModuleType.PhishingModule, campaign.Frequency, campaign.StartDate.AddDays(1), campaign.IsSchedule, campaign.BusinessDays);
                }
                // Get users batch based on overd days in which admin can send emails in multiple days in chunks.
                var userBatch = campaign.OverDays > 1 ? users.Skip(users.Count() / campaign.OverDays).ToList() : users.ToList();
                // Get phishing categories name
                List<int> categoryIds= new List<int>(Array.ConvertAll(campaign.CategoryIdList.Split(','),int.Parse));
				var campaignCategories = phishingCategories.Where(obj => categoryIds.Contains((int)obj.Id)).Select(x=> x.Title).ToList();
				string categoryNames  = string.Join(",", campaignCategories);
				// Save campaign history in database and get id of campaign history and set in user report table.
				PhishingCampaignHistory history = new()
				{
					CampaignRowId =campaign.RowId.ToString(),
				    Subject = categoryNames,
					StartedOn = DateTime.UtcNow,
					NumberOfUsers = userBatch.Count,
					Status = CampaignStatus.Active
                }; 
				// Save campaign in database
				 var historyCampaign =await _unitOfWork.PhishingHistoryRepository.Add(history);
                // This foreach loop firstly set random template and secondly send email to user and set Deliverd as true status of user and update user report.
                foreach (var user in userBatch)
                {
                    Random random = new Random();
                    var randomIndex = templates.Count() > 1 ? random.Next(0, userBatch.Count) : 0;
                    var template = templates[randomIndex].TemplateString;
                    template = template.Replace("{link}", user.AnchorLink);
					EmailServices.SendEmail(_config, template, user.Email, templates[randomIndex].Subject);
					var report = await _unitOfWork.UserPhishingReportRepository.GetById(user.Id);
					if (report is not null)
					{
						report.Deliverd = true;
						report.CampaignHistoryRowId = historyCampaign.Data.RowId.ToString();
						await _unitOfWork.UserPhishingReportRepository.Update(report);
                    }
                }
            }
		}
		public void ScheduleTrainingCampagin(int id)
		{

		}
		public void ScheduleQuizCampagin(int id)
		{

		}
	}
}
