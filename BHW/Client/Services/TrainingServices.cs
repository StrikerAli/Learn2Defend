using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.DashboardDTO;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.QueryResource.APIUrls;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using APIUrl = BHW.QueryResource.APIUrls.TrainingUrls;
namespace BHW.Client.Services
{
    public class TrainingServices : ITrainingServices
    {
        private readonly NavigationManager _navigationManager;
        private readonly IHttpService _httpService;
        public TrainingServices(IHttpService httpService)
        {
            _httpService = httpService;
        }
        public async Task<ServiceResponse<string>> CreateTrainingCampaignV2(TrainingCampaignV2 data)
        {
            string url = APIUrl.CreateTrainingCampaignV2;
            return await _httpService.Post<ServiceResponse<string>>(url, data);
        }
        public async Task<ServiceResponse<List<TrainingCampaignDTO>>> GetAllTrainingCampaignsV2()
        {
            string url = APIUrl.GetAllTrainingCampaignsV2;
            return await _httpService.Get<ServiceResponse<List<TrainingCampaignDTO>>>(url);
        }
        public async Task<ServiceResponse<TrainingCampaignDetailsDTO>> GetTrainingCampaignAnalyticsById(string Id)
        {
            string url = APIUrl.GetTrainingCampaignAnalyticsById + Id;
            return await _httpService.Get<ServiceResponse<TrainingCampaignDetailsDTO>>(url);
        }
        public async Task<ServiceResponse<RiskHistoryDTO>> GetTrainingCampaignGraphDataById(string Id)
        {
            string url = APIUrl.GetTrainingCampaignGraphDataById + Id;
            return await _httpService.Get<ServiceResponse<RiskHistoryDTO>>(url);
        }
        public async Task<ServiceResponse<List<UserTrainingReport>>> GetAllUserTrainingReportsByRowId(string Id)
        {
            string url = APIUrl.GetAllUserTrainingReportsByRowId + Id;
            return await _httpService.Get<ServiceResponse<List<UserTrainingReport>>>(url);
        }
        public async Task<ServiceResponse<TrainingCampaignV2>> GetTrainingCampaignV2ById(string Id)
        {
            string url = APIUrl.GetTrainingCampaignV2ById + Id;
            return await _httpService.Get<ServiceResponse<TrainingCampaignV2>>(url);
        }

        public async Task<ServiceResponse<string>> UpdateTrainingCampaignV2(TrainingCampaignV2 data)
        {
            string url = APIUrl.UpdateTrainingCampaignV2;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> CloneTrainingCampaignV2(TrainingCampaignV2 data)
        {
            string url = APIUrl.CloneTrainingCampaignV2;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
    }
}
