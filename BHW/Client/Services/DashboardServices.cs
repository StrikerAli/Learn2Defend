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
			return organization.Data;
		}
        public async Task<RiskHistoryDTO> GetOrganizationRiskHistory()
        {
            string url = "/api/Dashboard/GetOrganizationRiskHistory";
            var organization = await _httpService.Get<ServiceResponse<RiskHistoryDTO>>(url);
            return organization.Data;
        }
        public async Task<PhishingRiskDTO> GetPhishingRisk()
        {
            string url = "/api/Dashboard/GetPhishingRisk";
            var organization = await _httpService.Get<ServiceResponse<PhishingRiskDTO>>(url);
            return organization.Data;
        }
		public async Task<PhishingChartDTO> GetPhishingChartData()
		{
			string url = "/api/Dashboard/GetPhishingChartData";
			var organization = await _httpService.Get<ServiceResponse<PhishingChartDTO>>(url);
			return organization.Data;
		}
		public async Task<TrainingChartAnalyticDTO> GetTrainingChartAnalytics()
		{
			string url = "/api/Dashboard/GetTrainingChartAnalytics";
			var organization = await _httpService.Get<ServiceResponse<TrainingChartAnalyticDTO>>(url);
			return organization.Data;
		}
	}
}
