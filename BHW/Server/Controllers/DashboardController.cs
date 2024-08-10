using BHW.Common.DTO.DashboardDTO;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Common.StaticFunctions;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace BHW.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        public DashboardController(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }
        [HttpGet("GetOrganizationOverview")]
        public async Task<ServiceResponse<OrganizationDTO>> GetOrganizationOverview()
        {
            ServiceResponse<OrganizationDTO> response = new ServiceResponse<OrganizationDTO>();
            try
            {
                List<decimal> currentRisks = new();
                List<decimal> lastRisk = new();
                DateTime startOfCurrentMonth = new DateTime(DateTime.Now.Date.Year, DateTime.Now.Date.Month, 1);
                DateTime startOfLastMonth = new DateTime(DateTime.Now.Date.Year, DateTime.Now.AddMonths(-1).Date.Month, 1);
                DateTime endOfLastMonth = startOfLastMonth.AddMonths(1).AddDays(-1);
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var phishingCampaigns = await _unitOfWork.PhishingCampaignRepository.GetAll(x => x.AdminId == userId && x.IsDeleted == false);
                var trainingCampaigns = await _unitOfWork.AdminCourseRepository.GetAll(x => x.AdminUserID == userId);
                var assessmentCampigns = await _unitOfWork.CreateQuizRepository.GetAll(x => x.AdminUserID == userId);
                var phishingRecords = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.IsDeleted == false);
                // Create two new UserPhishingReport records
                var newRecord1 = new UserPhishingReport
                {
                    UserRowId = "user1",
                    FullName = "John Doe",
                    Email = "john.doe@example.com",
                    AdminId = 1,
                    CampaignId = "campaign1",
                    CampaignHistoryRowId = "history1",
                    Deliverd = true,
                    Click = false,
                    Opened = true,
                    Reply = false,
                    QRCodesScanned = false,
                    AttachmentOpend = false,
                    Macro = false,
                    DataEntered = false,
                    CallBack = false,
                    CallBackDataEntered = false,
                    Reported = true,
                    Bounced = false,
                    AnchorLink = "http://example.com",
                    Browser = "Chrome"
                };

                var newRecord2 = new UserPhishingReport
                {
                    UserRowId = "user2",
                    FullName = "Jane Smith",
                    Email = "jane.smith@example.com",
                    AdminId = 2,
                    CampaignId = "campaign2",
                    CampaignHistoryRowId = "history2",
                    Deliverd = true,
                    Click = true,
                    Opened = true,
                    Reply = false,
                    QRCodesScanned = true,
                    AttachmentOpend = false,
                    Macro = false,
                    DataEntered = false,
                    CallBack = false,
                    CallBackDataEntered = false,
                    Reported = true,
                    Bounced = false,
                    AnchorLink = "http://example.com",
                    Browser = "Firefox"
                };
                //empty out phishingRecords
                var phishingRecords2 = new List<UserPhishingReport>();
                // Add the new records to the existing list
                phishingRecords2.Add(newRecord1);
                phishingRecords2.Add(newRecord2);

                var trainingRecord1 = new TrainingRecord
                {
                    EmployeeId = 1,
                    EmployeeEmail = "john.doe@example.com",
                    FullName = "John Doe",
                    CourseUniqueId = "course1",
                    UserUniqueId = "user1",
                    Link = "http://example.com/course1",
                    AdminId = 101,
                    VimeoId = "vimeo1",
                    CourseVideoTime = "01:00:00",
                    WatchedTime = "00:30:00",
                    CourseSubmitDate = DateTime.Now,
                    IsWatched = true,
                    Remarks = "Good progress",
                    IsDeliverd = true,
                    IsClick = true,
                    Bounced = false,
                    MessageId = "msg1",
                    EmailTemplate = "template1"
                };

                var trainingRecord2 = new TrainingRecord
                {
                    EmployeeId = 2,
                    EmployeeEmail = "jane.smith@example.com",
                    FullName = "Jane Smith",
                    CourseUniqueId = "course2",
                    UserUniqueId = "user2",
                    Link = "http://example.com/course2",
                    AdminId = 102,
                    VimeoId = "vimeo2",
                    CourseVideoTime = "00:45:00",
                    WatchedTime = "00:20:00",
                    CourseSubmitDate = DateTime.Now,
                    IsWatched = false,
                    Remarks = "Needs improvement",
                    IsDeliverd = true,
                    IsClick = false,
                    Bounced = false,
                    MessageId = "msg2",
                    EmailTemplate = "template2"
                };

                var trainingRecords2 = new List<TrainingRecord>();
                trainingRecords2.Add(trainingRecord1);
                trainingRecords2.Add(trainingRecord2);


                var quizRecord1 = new QuizRecord
                {
                    EmployeeId = 1,
                    EmployeeEmail = "john.doe@example.com",
                    FullName = "John Doe",
                    QuizUniqueId = "quiz1",
                    UserUniqueId = "user1",
                    Link = "http://example.com/quiz1",
                    AdminId = 101,
                    TotalScore = 100,
                    ObtainScore = 90,
                    QuizSubmitDate = DateTime.Now,
                    IsSubmitted = true,
                    Remarks = "Excellent performance",
                    EmailTemplate = "template1",
                    EmailId = "email1",
                    IsDeliverd = true,
                    IsClick = true,
                    Bounced = false,
                    MessageId = "msg1",
                    Status = true
                };

                var quizRecord2 = new QuizRecord
                {
                    EmployeeId = 2,
                    EmployeeEmail = "jane.smith@example.com",
                    FullName = "Jane Smith",
                    QuizUniqueId = "quiz2",
                    UserUniqueId = "user2",
                    Link = "http://example.com/quiz2",
                    AdminId = 102,
                    TotalScore = 100,
                    ObtainScore = 75,
                    QuizSubmitDate = DateTime.Now,
                    IsSubmitted = true,
                    Remarks = "Good performance",
                    EmailTemplate = "template2",
                    EmailId = "email2",
                    IsDeliverd = true,
                    IsClick = false,
                    Bounced = false,
                    MessageId = "msg2",
                    Status = true
                };

                // Add the new records to a list
                var AssessmentRecords1 = new List<QuizRecord> { quizRecord1, quizRecord2 };


                var currentPhishingRecords = (from p in phishingCampaigns
                                              join r in phishingRecords
                                              on p.RowId.ToString() equals r.CampaignId
                                              where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now
                                              select new { r }).ToList();
                var lastPhishingRecords = (from p in phishingCampaigns
                                           join r in phishingRecords
                                           on p.RowId.ToString() equals r.CampaignId
                                           where p.DateCreated >= startOfLastMonth && p.DateCreated <= endOfLastMonth
                                           select new { r }).ToList();
                var trainingRecords = await _unitOfWork.TrainingRecordRepository.GetAll();
                var currentTrainingRecords = (from p in trainingCampaigns
                                              join r in trainingRecords
                                              on p.CourseUniqueId equals r.CourseUniqueId
                                              where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now
                                              select new { r }).ToList();
                var lastTrainingRecords = (from p in trainingCampaigns
                                           join r in trainingRecords
                                           on p.CourseUniqueId equals r.CourseUniqueId
                                           where p.DateCreated >= startOfLastMonth && p.DateCreated <= endOfLastMonth
                                           select new { r }).ToList();
                var assessmentRecords = await _unitOfWork.QuizRecordRepository.GetAll();
                var currentAssessmentRecords = (from p in assessmentCampigns
                                                join r in assessmentRecords
                                              on p.QuizUniqueId equals r.QuizUniqueId
                                                where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now
                                                select new { r }).ToList();
                var lastAssessmentRecords = (from p in assessmentCampigns
                                             join r in assessmentRecords
                                           on p.QuizUniqueId equals r.QuizUniqueId
                                             where p.DateCreated >= startOfLastMonth && p.DateCreated <= endOfLastMonth
                                             select new { r }).ToList();
                //Calculate Phishing Risk
                decimal phishingCurrentRisk = StaticFunctions.CalculatePhishingRisk(phishingRecords2.Count(), phishingRecords2.Count(x => x.Click));
                currentRisks.Add(phishingCurrentRisk);
                decimal phishingLastRisk = StaticFunctions.CalculatePhishingRisk(lastPhishingRecords.Count(), lastPhishingRecords.Count(x => x.r.Click));
                lastRisk.Add(phishingLastRisk);
                decimal phishingGrowth = StaticFunctions.CalculateGrowth(phishingCurrentRisk, phishingLastRisk);
                //Calculate Training Risk
                List<string> totalTimeList = new();
                trainingRecords2.ForEach(x =>
                {
                    totalTimeList.Add(x.CourseVideoTime);
                });
                TimeSpan totalCurrentTime = totalTimeList.SumTime();
                totalTimeList = new();
                trainingRecords2.ForEach(x =>
                {
                    totalTimeList.Add(x.WatchedTime);
                });
                TimeSpan totalCurrentWatch = totalTimeList.SumTime();
                decimal trainingCurrentRisk = StaticFunctions.CalculateTrainingRisk(totalCurrentTime, totalCurrentWatch);
                currentRisks.Add(trainingCurrentRisk);
                lastTrainingRecords.ForEach(x =>
                {
                    totalTimeList.Add(x.r.CourseVideoTime);
                });
                TimeSpan totalLastTime = totalTimeList.SumTime();
                totalTimeList = new();
                lastTrainingRecords.ForEach(x =>
                {
                    totalTimeList.Add(x.r.CourseVideoTime);
                });
                TimeSpan totalLastWatch = totalTimeList.SumTime();
                decimal trainingLastRisk = StaticFunctions.CalculateTrainingRisk(totalLastTime, totalLastWatch);
                lastRisk.Add(trainingLastRisk);
                decimal trainingGrowth = StaticFunctions.CalculateGrowth(trainingCurrentRisk, trainingLastRisk);
                // Calculate Assessment Risk
                decimal assessmentCurrentRisk = StaticFunctions.CalculateAssessmentRisk(AssessmentRecords1.Sum(x => x.TotalScore), AssessmentRecords1.Sum(x => x.ObtainScore));
                currentRisks.Add(assessmentCurrentRisk);
                decimal assessmentLastRisk = StaticFunctions.CalculateAssessmentRisk(lastAssessmentRecords.Sum(x => x.r.TotalScore), lastAssessmentRecords.Sum(x => x.r.ObtainScore));
                lastRisk.Add(assessmentLastRisk);
                decimal assessmentGrowth = StaticFunctions.CalculateGrowth(assessmentCurrentRisk, assessmentLastRisk);
                //Calculate Overall Risk
                decimal overallCurrentRisk = currentRisks.CalcualteOverallRisk();
                decimal overallLastRisk = lastRisk.CalcualteOverallRisk();
                decimal overallGrowth = StaticFunctions.CalculateGrowth(overallCurrentRisk, overallLastRisk);
                response.Data = new()
                {
                    PhishingRisk = phishingCurrentRisk,
                    PhishingGrowth = phishingGrowth,
                    PhishingLevel = phishingCurrentRisk > phishingLastRisk ? false : true,
                    TrainingRisk = trainingCurrentRisk,
                    TrainingGrowth = trainingGrowth,
                    TrainingLevel = trainingCurrentRisk > trainingLastRisk ? false : true,
                    AssessmentRisk = assessmentCurrentRisk,
                    AssessmentGrowth = assessmentGrowth,
                    AssessmentLevel = assessmentCurrentRisk > assessmentLastRisk ? false : true,
                    OverallRisk = overallCurrentRisk,
                    OverallGrowth = overallGrowth,
                    OverallLevel = overallCurrentRisk > overallLastRisk ? false : true,
                };
            }
            catch (Exception ex)
            {

            }
            return response;
        }
        [HttpGet("GetOrganizationRiskHistory")]
        public async Task<ServiceResponse<RiskHistoryDTO>> GetOrganizationRiskHistory()
        {
            ServiceResponse<RiskHistoryDTO> response = new();
            try
            {
                response.Data = new();
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var phishingCampaigns = await _unitOfWork.PhishingCampaignRepository.GetAll(x => x.AdminId == userId && x.IsDeleted == false);
                var trainingCampaigns = await _unitOfWork.AdminCourseRepository.GetAll(x => x.AdminUserID == userId);
                var assessmentCampigns = await _unitOfWork.CreateQuizRepository.GetAll(x => x.AdminUserID == userId);
                var phishingRecords = await _unitOfWork.UserPhishingReportRepository.GetAll(x=> x.IsDeleted == false);
                var trainingRecords = await _unitOfWork.TrainingRecordRepository.GetAll();
                var assessmentRecords = await _unitOfWork.QuizRecordRepository.GetAll();
                response.Data.Data.Add(0);
                for (int i = 6; i >= 1; i--)
                {
                    List<decimal> currentRisks = new();
                    DateTime monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    DateTime startDate = monthStart.AddMonths(-i);
                    DateTime endDate =startDate.AddMonths(1).AddDays(-1);
                    response.Data.Dates.Add(startDate.ToString("MMM-yy"));
                    var currentPhishingRecords = (from p in phishingCampaigns
                                                  join r in phishingRecords
                                                  on p.RowId.ToString() equals r.CampaignId
                                                  where p.DateCreated >= startDate && p.DateCreated <= endDate
                                                  select new { r }).ToList();
                    currentRisks.Add(StaticFunctions.CalculatePhishingRisk(currentPhishingRecords.Count(), currentPhishingRecords.Count(x => x.r.Click)));
                    var currentTrainingRecords = (from p in trainingCampaigns
                                                  join r in trainingRecords
                                                  on p.CourseUniqueId equals r.CourseUniqueId
                                                  where p.DateCreated >= startDate && p.DateCreated <= endDate
                                                  select new { r }).ToList();
                    List<string> totalTimeList = new();
                    currentTrainingRecords.ForEach(x =>
                    {
                        totalTimeList.Add(x.r.CourseVideoTime);
                    });
                    TimeSpan totalCurrentTime = totalTimeList.SumTime();
                    totalTimeList = new();
                    currentTrainingRecords.ForEach(x =>
                    {
                        totalTimeList.Add(x.r.CourseVideoTime);
                    });
                    TimeSpan totalCurrentWatch = totalTimeList.SumTime();
                    currentRisks.Add(StaticFunctions.CalculateTrainingRisk(totalCurrentTime, totalCurrentWatch));
                    var currentAssessmentRecords = (from p in assessmentCampigns
                                                    join r in assessmentRecords
                                                    on p.QuizUniqueId equals r.QuizUniqueId
                                                    where p.DateCreated >= startDate && p.DateCreated <= endDate
                                                    select new { r }).ToList();
                    currentRisks.Add(StaticFunctions.CalculateAssessmentRisk(currentAssessmentRecords.Sum(x => x.r.TotalScore), currentAssessmentRecords.Sum(x => x.r.ObtainScore)));
                    response.Data.Data.Add((int)currentRisks.CalcualteOverallRisk());
                }
                response.Data.RiskCore = response.Data.Data.CalcualteOverallRisk();
                response.Data.Data.Add(100);
            }
            catch (Exception ex)
            {

            }
            return response;
        }
        [HttpGet("GetPhishingRisk")]
        public async Task<ServiceResponse<PhishingRiskDTO>> GetPhishingRisk()
        {
            ServiceResponse<PhishingRiskDTO> response = new();
            response.Data = new();
            try
            {
                List<decimal> currentRisks = new();
                List<decimal> lastRisk = new();
                DateTime startOfCurrentMonth = new DateTime(DateTime.Now.Date.Year, DateTime.Now.Date.Month, 1);
                DateTime startOfLastMonth = new DateTime(DateTime.Now.Date.Year, DateTime.Now.AddMonths(-1).Date.Month, 1);
                DateTime endOfLastMonth = startOfLastMonth.AddMonths(1).AddDays(-1);
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var phishingCampaigns = await _unitOfWork.PhishingCampaignRepository.GetAll(x => x.AdminId == userId && x.IsDeleted == false);
                var phishingRecords = await _unitOfWork.UserPhishingReportRepository.GetAll(x=> x.IsDeleted == false);
                //Calculate Phishing Account Prone
                var currentPhishingAccountsRecords = (from p in phishingCampaigns
                                              join r in phishingRecords
                                              on p.RowId.ToString() equals r.CampaignId
                                              where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now //&& p.CategoryId == 4
                                              select new { r }).ToList();
                var lastPhishingAccountsRecords = (from p in phishingCampaigns
                                           join r in phishingRecords
                                           on p.RowId.ToString() equals r.CampaignId
                                           where p.DateCreated >= startOfLastMonth && p.DateCreated <= endOfLastMonth //&& p.CategoryId == 4
                                           select new { r }).ToList();
                decimal phishingAccountCurrentProne = StaticFunctions.CalculatePhishingRisk(currentPhishingAccountsRecords.Count(), currentPhishingAccountsRecords.Count(x => x.r.Click));
                currentRisks.Add(phishingAccountCurrentProne);
                decimal phishingAccountLastProne = StaticFunctions.CalculatePhishingRisk(lastPhishingAccountsRecords.Count(), lastPhishingAccountsRecords.Count(x => x.r.Click));
                lastRisk.Add(phishingAccountLastProne);
                decimal phishingAccountGrowth = StaticFunctions.CalculateGrowth(phishingAccountCurrentProne, phishingAccountLastProne);
                //Calculate Phishing Campaign Prone
                var currentPhishingCampaignRecords = (from p in phishingCampaigns
                                                      join r in phishingRecords
                                                      on p.RowId.ToString() equals r.CampaignId
                                                      where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now //&& p.CategoryId == 7
                                                      select new { r }).ToList();
                var lastPhishingCampaignRecords = (from p in phishingCampaigns
                                                   join r in phishingRecords
                                                   on p.RowId.ToString() equals r.CampaignId
                                                   where p.DateCreated >= startOfLastMonth && p.DateCreated <= endOfLastMonth //&& p.CategoryId == 7
                                                   select new { r }).ToList();
                decimal phishingCampaignCurrentProne = StaticFunctions.CalculatePhishingRisk(currentPhishingCampaignRecords.Count(), currentPhishingCampaignRecords.Count(x => x.r.Click));
                currentRisks.Add(phishingCampaignCurrentProne);
                decimal phishingCampaignLastProne = StaticFunctions.CalculatePhishingRisk(lastPhishingCampaignRecords.Count(), lastPhishingCampaignRecords.Count(x => x.r.Click));
                lastRisk.Add(phishingCampaignLastProne);
                decimal phishingCampaignGrowth = StaticFunctions.CalculateGrowth(phishingCampaignCurrentProne, phishingCampaignLastProne);
                //Calculate Phishing Industry Prone
                var currentPhishingIndustryRecords = (from p in phishingCampaigns
                                                      join r in phishingRecords
                                                      on p.RowId.ToString() equals r.CampaignId
                                                      where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now //&& p.CategoryId == 5
                                                      select new { r }).ToList();
                var lastPhishingIndustryRecords = (from p in phishingCampaigns
                                                   join r in phishingRecords
                                                   on p.RowId.ToString() equals r.CampaignId
                                                   where p.DateCreated >= startOfLastMonth && p.DateCreated <= endOfLastMonth //&& p.CategoryId == 5
                                                   select new { r }).ToList();
                decimal phishingIndustryCurrentProne = StaticFunctions.CalculatePhishingRisk(currentPhishingIndustryRecords.Count(), currentPhishingIndustryRecords.Count(x => x.r.Click));
                currentRisks.Add(phishingIndustryCurrentProne);
                decimal phishingIndustryLastProne = StaticFunctions.CalculatePhishingRisk(lastPhishingIndustryRecords.Count(), lastPhishingIndustryRecords.Count(x => x.r.Click));
                lastRisk.Add(phishingIndustryLastProne);
                decimal phishingIndustryGrowth = StaticFunctions.CalculateGrowth(phishingIndustryCurrentProne, phishingIndustryLastProne);
                //Calculate Overall Risk
                decimal overallCurrentRisk = currentRisks.CalcualteOverallRisk();
                decimal overallLastRisk = lastRisk.CalcualteOverallRisk();
                decimal overallGrowth = StaticFunctions.CalculateGrowth(overallCurrentRisk, overallLastRisk);
                response.Data = new()
                {
                   AccountPhishingProne = phishingAccountCurrentProne,
                   AccountPhishingGrowth = phishingAccountGrowth,
                   AccountPhishingLevel = phishingAccountCurrentProne > phishingAccountLastProne ? false : true,
                   LastCampaignsProne = phishingCampaignCurrentProne ,
                   LastCampaignsGrowth = phishingCampaignGrowth,
                   LastCampaignsLevel = phishingCampaignCurrentProne > phishingCampaignLastProne ? false : true,
                   IndustryCampaignProne = phishingIndustryCurrentProne ,
                   IndustryCampaignGrowth = phishingIndustryGrowth,
                   IndustryCampaignLevel = phishingIndustryCurrentProne > phishingIndustryLastProne ? false : true,
                   OverallProne = overallCurrentRisk,
                   OverallGrowth = overallGrowth,
                   OverallLevel = overallCurrentRisk > overallLastRisk ? false : true,
                };
            }
            catch (Exception ex)
            {

            }
            return response;
        }
        [HttpGet("GetPhishingChartData")]
        public async Task<ServiceResponse<PhishingChartDTO>> GetPhishingChartData()
        {
			ServiceResponse<PhishingChartDTO> response = new();
			response.Data = new();
			try
			{
				List<decimal> currentRisks = new();
				List<decimal> lastRisk = new();
				DateTime startOfCurrentMonth = new DateTime(DateTime.Now.Date.Year, DateTime.Now.Date.Month, 1);
				DateTime startOfLastMonth = new DateTime(DateTime.Now.Date.Year, DateTime.Now.AddMonths(-6).Date.Month, 1);
				DateTime endOfLastMonth = startOfLastMonth.AddMonths(1).AddDays(-1);
				int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
				var phishingCampaigns = await _unitOfWork.PhishingCampaignRepository.GetAll(x => x.AdminId == userId);
				var phishingRecords = await _unitOfWork.UserPhishingReportRepository.GetAll();
				//Calculate Average of All Clicks
				var phishingAllRecords = (from p in phishingCampaigns
													  join r in phishingRecords
													  on p.RowId.ToString() equals r.CampaignId
													  where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now
													  select new { r }).ToList();
                response.Data.Clicks = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.Click), phishingAllRecords.Count());
                response.Data.Replies = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.Reply), phishingAllRecords.Count());
                response.Data.QRCodesScanned = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.QRCodesScanned), phishingAllRecords.Count());
                response.Data.AttachmentOpend = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.AttachmentOpend), phishingAllRecords.Count());
                response.Data.DataEntered = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.DataEntered), phishingAllRecords.Count());
                response.Data.CallBack = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.CallBack), phishingAllRecords.Count());
                response.Data.CallBackDataEntered = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.CallBackDataEntered), phishingAllRecords.Count());
                response.Data.Reported = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.Reported), phishingAllRecords.Count());
                response.Data.PhishProne = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.Click), phishingAllRecords.Count());
                response.Data.IndustryAverage = StaticFunctions.CalculateAveragePercentage(phishingAllRecords.Count(x=> x.r.Click), phishingAllRecords.Count());
			}
			catch (Exception ex)
			{

			}
			return response;
		}
		[HttpGet("GetTrainingChartAnalytics")]
		public async Task<ServiceResponse<TrainingChartAnalyticDTO>> GetTrainingChartAnalytics()
		{
			ServiceResponse<TrainingChartAnalyticDTO> response = new();
			try
			{
				response.Data = new();
				int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
				var trainingCampaigns = await _unitOfWork.AdminCourseRepository.GetAll(x => x.AdminUserID == userId);
				var trainingRecords = await _unitOfWork.TrainingRecordRepository.GetAll();
				response.Data.Data.Add(0);
				for (int i = 6; i >= 1; i--)
				{
					DateTime monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
					DateTime startDate = monthStart.AddMonths(-i);
					DateTime endDate = startDate.AddMonths(1).AddDays(-1);
					response.Data.Dates.Add(startDate.ToString("MMM-yy"));
					var currentTrainingRecords = (from p in trainingCampaigns
												  join r in trainingRecords
												  on p.CourseUniqueId equals r.CourseUniqueId
												  where p.DateCreated >= startDate && p.DateCreated <= endDate
												  select new { r }).ToList();
					List<string> totalTimeList = new();
					currentTrainingRecords.ForEach(x =>
					{
						totalTimeList.Add(x.r.CourseVideoTime);
					});
					TimeSpan totalCurrentTime = totalTimeList.SumTime();
					totalTimeList = new();
					currentTrainingRecords.ForEach(x =>
					{
						totalTimeList.Add(x.r.CourseVideoTime);
					});
					TimeSpan totalCurrentWatch = totalTimeList.SumTime();
					response.Data.Data.Add((int)StaticFunctions.CalculateTrainingAveragePercentage(totalCurrentTime, totalCurrentWatch));
				}
				response.Data.Data.Add(100);
			}
			catch (Exception ex)
			{

			}
			return response;
        }
        [HttpGet("GetTrainingRecentCampaignProgress")]
        public async Task<ServiceResponse<PhishingRiskDTO>> GetTrainingRecentCampaignProgress()
        {
            ServiceResponse<PhishingRiskDTO> response = new();
            response.Data = new();
            try
            {
                List<decimal> currentRisks = new();
                List<decimal> lastRisk = new();
                DateTime startOfCurrentMonth = new DateTime(DateTime.Now.Date.Year, DateTime.Now.Date.Month, 1);
                DateTime startOfLastMonth = new DateTime(DateTime.Now.Date.Year, DateTime.Now.AddMonths(-1).Date.Month, 1);
                DateTime endOfLastMonth = startOfLastMonth.AddMonths(1).AddDays(-1);
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var phishingCampaigns = await _unitOfWork.AdminPhishingRepository.GetAll(x => x.AdminUserID == userId);
                var phishingRecords = await _unitOfWork.PhishingRecordRepository.GetAll();
                //Calculate Phishing Account Prone
                var currentPhishingAccountsRecords = (from p in phishingCampaigns
                                                      join r in phishingRecords
                                                      on p.PhishingUniqueId equals r.PhishingUniqueId
                                                      where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now && p.CategoryId == 4
                                                      select new { r }).ToList();
                var lastPhishingAccountsRecords = (from p in phishingCampaigns
                                                   join r in phishingRecords
                                                   on p.PhishingUniqueId equals r.PhishingUniqueId
                                                   where p.DateCreated >= startOfLastMonth && p.DateCreated <= endOfLastMonth && p.CategoryId == 4
                                                   select new { r }).ToList();
                decimal phishingAccountCurrentProne = StaticFunctions.CalculatePhishingRisk(currentPhishingAccountsRecords.Count(), currentPhishingAccountsRecords.Count(x => x.r.IsClick));
                currentRisks.Add(phishingAccountCurrentProne);
                decimal phishingAccountLastProne = StaticFunctions.CalculatePhishingRisk(lastPhishingAccountsRecords.Count(), lastPhishingAccountsRecords.Count(x => x.r.IsClick));
                lastRisk.Add(phishingAccountLastProne);
                decimal phishingAccountGrowth = StaticFunctions.CalculateGrowth(phishingAccountCurrentProne, phishingAccountLastProne);
                //Calculate Phishing Campaign Prone
                var currentPhishingCampaignRecords = (from p in phishingCampaigns
                                                      join r in phishingRecords
                                                      on p.PhishingUniqueId equals r.PhishingUniqueId
                                                      where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now && p.CategoryId == 7
                                                      select new { r }).ToList();
                var lastPhishingCampaignRecords = (from p in phishingCampaigns
                                                   join r in phishingRecords
                                                   on p.PhishingUniqueId equals r.PhishingUniqueId
                                                   where p.DateCreated >= startOfLastMonth && p.DateCreated <= endOfLastMonth && p.CategoryId == 7
                                                   select new { r }).ToList();
                decimal phishingCampaignCurrentProne = StaticFunctions.CalculatePhishingRisk(currentPhishingCampaignRecords.Count(), currentPhishingCampaignRecords.Count(x => x.r.IsClick));
                currentRisks.Add(phishingCampaignCurrentProne);
                decimal phishingCampaignLastProne = StaticFunctions.CalculatePhishingRisk(lastPhishingCampaignRecords.Count(), lastPhishingCampaignRecords.Count(x => x.r.IsClick));
                lastRisk.Add(phishingCampaignLastProne);
                decimal phishingCampaignGrowth = StaticFunctions.CalculateGrowth(phishingCampaignCurrentProne, phishingCampaignLastProne);
                //Calculate Phishing Industry Prone
                var currentPhishingIndustryRecords = (from p in phishingCampaigns
                                                      join r in phishingRecords
                                                      on p.PhishingUniqueId equals r.PhishingUniqueId
                                                      where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now && p.CategoryId == 5
                                                      select new { r }).ToList();
                var lastPhishingIndustryRecords = (from p in phishingCampaigns
                                                   join r in phishingRecords
                                                   on p.PhishingUniqueId equals r.PhishingUniqueId
                                                   where p.DateCreated >= startOfLastMonth && p.DateCreated <= endOfLastMonth && p.CategoryId == 5
                                                   select new { r }).ToList();
                decimal phishingIndustryCurrentProne = StaticFunctions.CalculatePhishingRisk(currentPhishingIndustryRecords.Count(), currentPhishingIndustryRecords.Count(x => x.r.IsClick));
                currentRisks.Add(phishingIndustryCurrentProne);
                decimal phishingIndustryLastProne = StaticFunctions.CalculatePhishingRisk(lastPhishingIndustryRecords.Count(), lastPhishingIndustryRecords.Count(x => x.r.IsClick));
                lastRisk.Add(phishingIndustryLastProne);
                decimal phishingIndustryGrowth = StaticFunctions.CalculateGrowth(phishingIndustryCurrentProne, phishingIndustryLastProne);
                //Calculate Overall Risk
                decimal overallCurrentRisk = currentRisks.CalcualteOverallRisk();
                decimal overallLastRisk = lastRisk.CalcualteOverallRisk();
                decimal overallGrowth = StaticFunctions.CalculateGrowth(overallCurrentRisk, overallLastRisk);
                response.Data = new()
                {
                    AccountPhishingProne = phishingAccountCurrentProne,
                    AccountPhishingGrowth = phishingAccountGrowth,
                    AccountPhishingLevel = phishingAccountCurrentProne > phishingAccountLastProne ? false : true,
                    LastCampaignsProne = phishingCampaignCurrentProne,
                    LastCampaignsGrowth = phishingCampaignGrowth,
                    LastCampaignsLevel = phishingCampaignCurrentProne > phishingCampaignLastProne ? false : true,
                    IndustryCampaignProne = phishingIndustryCurrentProne,
                    IndustryCampaignGrowth = phishingIndustryGrowth,
                    IndustryCampaignLevel = phishingIndustryCurrentProne > phishingIndustryLastProne ? false : true,
                    OverallProne = overallCurrentRisk,
                    OverallGrowth = overallGrowth,
                    OverallLevel = overallCurrentRisk > overallLastRisk ? false : true,
                };
            }
            catch (Exception ex)
            {

            }
            return response;
        }
		[HttpGet("GetTrainingActivityChart")]
		public async Task<ServiceResponse<TrainingActivityChartDTO>> GetTrainingActivityChart()
		{
			ServiceResponse<TrainingActivityChartDTO> response = new();
            try
            {
				int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
				response.Message = "Training Chart data not found.";
				var trainingRecords = await _unitOfWork.UserTrainingReportRepositiry.GetAll(x => x.IsActive && x.AdminId == userId);
                if (trainingRecords is not null && trainingRecords.Any())
                {
                    response.Data = new TrainingActivityChartDTO
                    {
                        Completed = trainingRecords.Count(x => x.IsWatched || x.IsSubmitted),
                        Inprogress = trainingRecords.Count(x => x.IsWatched == false || x.IsSubmitted == false),
                        NotStarted = trainingRecords.Count(x => x.IsWatched == false || x.IsSubmitted == false),
                        PastDue = trainingRecords.Count(x => x.IsWatched || x.IsSubmitted)
                    };
                    response.Message = "Training Chart data.";
                    response.Success = true;

				}
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
            }
            return response;
		}
		[HttpGet("GetRecentTrainingCampaignsStatus")]
		public async Task<ServiceResponse<List<TrainingRecentStatusDTO>>> GetRecentTrainingCampaignsStatus()
		{
			ServiceResponse<List<TrainingRecentStatusDTO>> response = new();
            response.Data = new List<TrainingRecentStatusDTO>();
			try
			{
				int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
				response.Message = "Training campaign recent data not found.";
                DateTime startDate = DateTime.UtcNow.AddDays(-20);
				var campaignList = await _unitOfWork.TrainingCampaignV2Repositiry.GetAll(x => x.IsActive && x.AdminId == userId && x.StartDate.Date >= startDate.Date);
				if (campaignList is not null && campaignList.Any())
				{
                   await campaignList.ForEachAsync(async x =>
                    {
                        var trainingRecords = await _unitOfWork.UserTrainingReportRepositiry.GetAll(x => x.CampaignRowId == x.RowId.ToString());
                        TrainingRecentStatusDTO trainingRecent = new TrainingRecentStatusDTO()
                        {
                            CampaignId = x.RowId.ToString(),
                           CampaignName = x.Name,
                           Value = StaticFunctions.CalculateAveragePercentage(trainingRecords.Count(x=> x.IsWatched || x.IsSubmitted),trainingRecords.Count())
                        };
                        response.Data.Add(trainingRecent);
					});
					response.Message = "Training campaign recent data.";
					response.Success = true;

				}
			}
			catch (Exception ex)
			{
				response.Exception = ex.Message;
			}
			return response;
		}
        [HttpGet("GetProficiencyAssessmentChartData")]
        public async Task<ServiceResponse<string>> GetProficiencyAssessmentChartData()
        {
            ServiceResponse<string> response = new();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var allAssesements = await _unitOfWork.TrainingCampaignV2Repositiry.GetAllWithNavigations(x => x.IsActive && x.AdminId == userId);
                var groupByData = allAssesements.GroupBy(x => x.CampaignCategories.GroupBy(x => x.CategoryName)); 
            }
            catch (Exception)
            {

                throw;
            }
            return response;
        }


    }
}
