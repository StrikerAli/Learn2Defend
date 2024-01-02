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
	}
}
