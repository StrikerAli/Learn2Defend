using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.DashboardDTO;
using BHW.Common.ResponseModel;
using Microsoft.AspNetCore.Components;

namespace BHW.Client.Services
{
	public class DashboardServices : IDashboardServices
	{
		private readonly IHttpService _httpService;
		private readonly HttpClient _httpClient;
		public DashboardServices(IHttpService httpService, HttpClient httpClient)
		{
			_httpService = httpService;
			_httpClient = httpClient;
		}
		public async Task<OrganizationDTO> GetOrganizationOverview()
		{
			string url = "/api/Dashboard/GetOrganizationOverview";
			var organization =await _httpService.Get<ServiceResponse<OrganizationDTO>>(url);
			return organization.Data ?? new OrganizationDTO();
		}
        public async Task<RiskHistoryDTO> GetOrganizationRiskHistory()
        {
            string url = "/api/Dashboard/GetOrganizationRiskHistory";
            var organization = await _httpService.Get<ServiceResponse<RiskHistoryDTO>>(url);
            return organization.Data ?? new RiskHistoryDTO();
        }
        public async Task<PhishingRiskDTO> GetPhishingRisk()
        {
            string url = "/api/Dashboard/GetPhishingRisk";
            var organization = await _httpService.Get<ServiceResponse<PhishingRiskDTO>>(url);
            return organization.Data ?? new PhishingRiskDTO();
        }
		public async Task<PhishingChartDTO> GetPhishingChartData()
		{
			string url = "/api/Dashboard/GetPhishingChartData";
			var organization = await _httpService.Get<ServiceResponse<PhishingChartDTO>>(url);
			return organization.Data ?? new PhishingChartDTO();
		}
		public async Task<TrainingChartAnalyticDTO> GetTrainingChartAnalytics()
		{
			string url = "/api/Dashboard/GetTrainingChartAnalytics";
			var organization = await _httpService.Get<ServiceResponse<TrainingChartAnalyticDTO>>(url);
			return organization.Data ?? new TrainingChartAnalyticDTO();
		}
		public async Task<TrainingActivityChartDTO> GetTrainingActivityChart()
		{
			string url = "/api/Dashboard/GetTrainingActivityChart";
			var organization = await _httpService.Get<ServiceResponse<TrainingActivityChartDTO>>(url);
			return organization.Data ?? new TrainingActivityChartDTO();
		}
		public async Task<List<TrainingRecentStatusDTO>> GetRecentTrainingCampaignsStatus()
		{
			string url = "/api/Dashboard/GetRecentTrainingCampaignsStatus";
			var organization = await _httpService.Get<ServiceResponse<List<TrainingRecentStatusDTO>>>(url);
			if (organization.Data is null)
			{
				return new List<TrainingRecentStatusDTO>();
			}
			return organization.Data;
		}
		public async Task<List<TrainingRecentStatusDTO>> GetProficiencyAssessmentChartData()
		{
			string url = "/api/Dashboard/GetProficiencyAssessmentChartData";
			var organization = await _httpService.Get<ServiceResponse<List<TrainingRecentStatusDTO>>>(url);
			if (organization.Data is null)
			{
				return new List<TrainingRecentStatusDTO>();
			}
			return organization.Data;
		}
	}
}
