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
		public async Task<ServiceResponse<string>> GetOrganizationRiskHistory()
		{
			ServiceResponse<string> response = new();
			try
			{
				DateTime startOfMonth = new DateTime(DateTime.Now.Date.Year, DateTime.Now.Date.Month, 1);
				DateTime startOfLastSixMonth = startOfMonth.AddMonths(-6);
				DateTime currentDate = DateTime.Now;
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var phishingCampaigns = await _unitOfWork.AdminPhishingRepository.GetAll(x => x.AdminUserID == userId);
                var phishingRecords = await _unitOfWork.PhishingRecordRepository.GetAll();
                var currentPhishingRecords = (from p in phishingCampaigns
                                              join r in phishingRecords
                                              on p.PhishingUniqueId equals r.PhishingUniqueId
                                              where p.DateCreated >= startOfLastSixMonth && p.DateCreated <= currentDate
                                              select new { r }).ToList();
				decimal phishingRiskScore = StaticFunctions.CalculatePhishingRisk(currentPhishingRecords.Count(), currentPhishingRecords.Count(x => x.r.IsClick));

            }
			catch (Exception ex)
			{

			}
			return response;
        }
    }
}
