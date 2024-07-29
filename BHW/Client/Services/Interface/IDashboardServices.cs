using BHW.Common.DTO.DashboardDTO;

namespace BHW.Client.Services.Interface
{
	public interface IDashboardServices
	{
		Task<OrganizationDTO> GetOrganizationOverview();
		Task<RiskHistoryDTO> GetOrganizationRiskHistory();
		Task<PhishingRiskDTO> GetPhishingRisk();
		Task<PhishingChartDTO> GetPhishingChartData();
		Task<TrainingChartAnalyticDTO> GetTrainingChartAnalytics();
		Task<TrainingActivityChartDTO> GetTrainingActivityChart();
		Task<List<TrainingRecentStatusDTO>> GetRecentTrainingCampaignsStatus();
	}
}
