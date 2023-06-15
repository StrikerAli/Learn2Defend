using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;
using BHW.QueryResource.APIUrls;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;

namespace BHW.Client.Services
{
    public class PhishingServices  : IPhishingServices
    {
        private IHttpService _httpService;
        public PhishingServices(IHttpService httpService)
        {
            _httpService = httpService;
        }
        public async Task<ServiceResponse<string>> SavePhishingCategory(PhishingCategoryDTO categoryDTO)
        {
            string url = APIURL.SaveVideoCategoryUrl;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, categoryDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdatePhishingCategory(PhishingCategoryDTO categoryDTO)
        {
            string url = APIURL.UpdateVideoCategoryUrl;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, categoryDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> DeletePhishingCategory(int Id)
        {
            string url = APIURL.DeleteVideoCategoryByIdUrl + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<PhishingCategoryDTO>> GetPhishingCategoryList()
        {
            string url = APIURL.GetAllVideoCategoriesListUrl;
            ServiceResponse<List<PhishingCategoryDTO>> response = await _httpService.Get<ServiceResponse<List<PhishingCategoryDTO>>>(url);
            return response.Data;
        }
    }
}
