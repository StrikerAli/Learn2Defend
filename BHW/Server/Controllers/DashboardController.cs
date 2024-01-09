using BHW.Common.DTO.DashboardDTO;
using BHW.Common.ResponseModel;
using BHW.Common.StaticFunctions;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
                var phishingCampaigns = await _unitOfWork.AdminPhishingRepository.GetAll(x => x.AdminUserID == userId);
                var trainingCampaigns = await _unitOfWork.AdminCourseRepository.GetAll(x => x.AdminUserID == userId);
                var assessmentCampigns = await _unitOfWork.CreateQuizRepository.GetAll(x => x.AdminUserID == userId);
                var phishingRecords = await _unitOfWork.PhishingRecordRepository.GetAll();
                var currentPhishingRecords = (from p in phishingCampaigns
                                              join r in phishingRecords
                                              on p.PhishingUniqueId equals r.PhishingUniqueId
                                              where p.DateCreated >= startOfCurrentMonth && p.DateCreated <= DateTime.Now
                                              select new { r }).ToList();
                var lastPhishingRecords = (from p in phishingCampaigns
                                           join r in phishingRecords
                                           on p.PhishingUniqueId equals r.PhishingUniqueId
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
                decimal phishingCurrentRisk = StaticFunctions.CalculatePhishingRisk(currentPhishingRecords.Count(), currentPhishingRecords.Count(x => x.r.IsClick));
                currentRisks.Add(phishingCurrentRisk);
                decimal phishingLastRisk = StaticFunctions.CalculatePhishingRisk(lastPhishingRecords.Count(), lastPhishingRecords.Count(x => x.r.IsClick));
                lastRisk.Add(phishingLastRisk);
                decimal phishingGrowth = StaticFunctions.CalculateGrowth(phishingCurrentRisk, phishingLastRisk);
                //Calculate Training Risk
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
                decimal assessmentCurrentRisk = StaticFunctions.CalculateAssessmentRisk(currentAssessmentRecords.Sum(x => x.r.TotalScore), currentAssessmentRecords.Sum(x => x.r.ObtainScore));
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
                var phishingCampaigns = await _unitOfWork.AdminPhishingRepository.GetAll(x => x.AdminUserID == userId);
                var trainingCampaigns = await _unitOfWork.AdminCourseRepository.GetAll(x => x.AdminUserID == userId);
                var assessmentCampigns = await _unitOfWork.CreateQuizRepository.GetAll(x => x.AdminUserID == userId);
                var phishingRecords = await _unitOfWork.PhishingRecordRepository.GetAll();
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
                                                  on p.PhishingUniqueId equals r.PhishingUniqueId
                                                  where p.DateCreated >= startDate && p.DateCreated <= endDate
                                                  select new { r }).ToList();
                    currentRisks.Add(StaticFunctions.CalculatePhishingRisk(currentPhishingRecords.Count(), currentPhishingRecords.Count(x => x.r.IsClick)));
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
        [HttpGet("GetTrainingChartData")]
        public async Task<ServiceResponse<PhishingRiskDTO>> GetTrainingChartData()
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

	}
}
