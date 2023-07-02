using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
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
        #region Phishing Category
        public async Task<ServiceResponse<string>> SavePhishingCategory(PhishingCategoryDTO categoryDTO)
        {
            string url = APIURL.SavePhishingCategory;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, categoryDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdatePhishingCategory(PhishingCategoryDTO categoryDTO)
        {
            string url = APIURL.UpdatePhishingCategory;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, categoryDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> DeletePhishingCategory(int Id)
        {
            string url = APIURL.DeletePhishingCategoryById + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<PhishingCategoryDTO>> GetPhishingCategoryList()
        {
            string url = APIURL.GetAllPhishingCategoriesList;
            ServiceResponse<List<PhishingCategoryDTO>> response = await _httpService.Get<ServiceResponse<List<PhishingCategoryDTO>>>(url);
            return response.Data;
        }
        #endregion

        #region Phishing Email Templates
        public async Task<ServiceResponse<string>> SaveEmailTemplate(EmailTemplateDTO categoryDTO)
        {
            string url = APIURL.SaveEmailTemplate;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, categoryDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateEmailTemplate(EmailTemplateDTO categoryDTO)
        {
            string url = APIURL.UpdateEmailTmplate;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, categoryDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteEmailTemplate(int Id)
        {
            string url = APIURL.DeleteEmailTemplate + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<EmailTemplateDTO>> GetEmailTemplateList()
        {
            string url = APIURL.GetEmailTemplateList;
            ServiceResponse<List<EmailTemplateDTO>> response = await _httpService.Get<ServiceResponse<List<EmailTemplateDTO>>>(url);
            return response.Data;
        }
        #endregion

        #region Admin Phishing Setup
        public async Task<List<EmailTemplateDTO>> GetEmailTemplatesByCategoryId(int id)
        {
            string url = APIURL.GetAllEmailTemplatesByCategoryId+id;
            ServiceResponse<List<EmailTemplateDTO>> response = await _httpService.Get<ServiceResponse<List<EmailTemplateDTO>>>(url);
            return response.Data;
        }

        public async Task<ServiceResponse<string>> SaveAdminPhishing(AdminPhishingDTO phishingDTO)
        {
            string url = APIURL.SaveAdminPhishing;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, phishingDTO);
            return response;
        }

        public async Task<List<AdminPhishingDTO>> GetAdminPhishingCampaignList()
        {
            string url = APIURL.GetAdminPhishingCampaign;
            ServiceResponse<List<AdminPhishingDTO>> response = await _httpService.Get<ServiceResponse<List<AdminPhishingDTO>>>(url);
            return response.Data;
        }

        public async Task<ServiceResponse<string>> DeleteAdminPhishingCampaign(int id)
        {
            string url = APIURL.DeleteAdminPhishingCampaignById + id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }

        public async Task<List<PhishingRecord>> GetPhishingRecordByPhishingId(string id)
        {
            string url = APIURL.GetPhishingRecordByPhishingId + id;
            ServiceResponse<List<PhishingRecord>> response = await _httpService.Get<ServiceResponse<List<PhishingRecord>>>(url);
            return response.Data;
        }
        #endregion

        #region User Phishing Tracking
        public async Task<ServiceResponse<string>> TrackUserPhishingLink(string phishingId, string userId)
        {
            string url = APIURL.TrackUserPhishingClick + "?phishingId=" + phishingId + "&userId=" + userId;
            ServiceResponse<string> response = await _httpService.Get<ServiceResponse<string>>(url);
            return response;
        }
        #endregion
    }
}
