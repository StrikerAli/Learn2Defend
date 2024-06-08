using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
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
    }
}
