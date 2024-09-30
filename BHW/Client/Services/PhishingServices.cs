using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.AdminModels;
using BHW.Common.DTO.CommonDTO;
using BHW.Common.DTO.DashboardDTO;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.QueryResource.APIUrls;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
using PhishingUrl = BHW.QueryResource.APIUrls.PhishingUrls;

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
        public async Task<List<EmailTemplateDTO>> GetNotificationTemplateList()
        {
            string url = APIURL.GetAllNotificationTemplateList;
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
        public async Task<List<EmailTemplateDTO>> GetAllEmailTemplatesByNotifyTypeId(int id)
        {
            string url = APIURL.GetAllEmailTemplatesByNotifyTypeId + id;
            ServiceResponse<List<EmailTemplateDTO>> response = await _httpService.Get<ServiceResponse<List<EmailTemplateDTO>>>(url);
            return response.Data;
        }

        public async Task<ServiceResponse<List<DeliveryStatus>>> SaveAdminPhishing(AdminPhishingDTO phishingDTO)
        {
            string url = APIURL.SaveAdminPhishing;
            ServiceResponse<List<DeliveryStatus>> response = await _httpService.Post<ServiceResponse<List<DeliveryStatus>>>(url, phishingDTO);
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
        public async Task<ServiceResponse<string>> TrackUserPhishingLink(string phishingId, string userId, string browser)
        {
            string url = APIURL.TrackUserPhishingClick + "?phishingId=" + phishingId + "&userId=" + userId + "&browser=" + browser;
            ServiceResponse<string> response = await _httpService.Get<ServiceResponse<string>>(url);
            return response;
        }
        #endregion

        #region Phoshing Domain
        public async Task<ServiceResponse<string>> SavePhishingDomain(PhishingDomainDTO domainDTO)
        {
            string url = APIURL.SavePhishingDomain;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, domainDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdatePhishingDomain(PhishingDomainDTO domainDTO)
        {
            string url = APIURL.UpdatePhishingDomain;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, domainDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> DeletePhishingDomain(int Id)
        {
            string url = APIURL.DeletePhishingDomainById + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<PhishingDomainDTO>> GetPhishingDomainList()
        {
            string url = APIURL.GetAllPhishingDomainList;
            ServiceResponse<List<PhishingDomainDTO>> response = await _httpService.Get<ServiceResponse<List<PhishingDomainDTO>>>(url);
            return response.Data;
        }
        #endregion

        #region Root Domain
        public async Task<ServiceResponse<string>> SaveRootDomain(RootDomainDTO domainDTO)
        {
            string url = APIURL.SaveRootDomain;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, domainDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateRootDomain(RootDomainDTO domainDTO)
        {
            string url = APIURL.UpdateRootDomain;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, domainDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteRootDomain(int Id)
        {
            string url = APIURL.DeleteRootDomainById + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<RootDomainDTO>> GetRootDomainList()
        {
            string url = APIURL.GetAllRootDomainList;
            ServiceResponse<List<RootDomainDTO>> response = await _httpService.Get<ServiceResponse<List<RootDomainDTO>>>(url);
            return response.Data;
        }
        #endregion
        #region Phishing Analytics
        public async Task<ServiceResponse<PhishingAnalyticsData>> GetPhishingAnalyticsById(string id)
        {
            ServiceResponse<PhishingAnalyticsData> response = new ServiceResponse<PhishingAnalyticsData>();
            string url = APIURL.GetPhishingAnalyticsById + id;
            var result = await _httpService.Get<ServiceResponse<PhishingAnalyticsData>>(url);
            return result;
        }
        #endregion
        #region Send Test Email
        public async Task<ServiceResponse<string>> SendPhishingEmailToAdmin(int id)
        {
            string url = APIURL.SendPhishingEmailToAdmin + id;
            var result = await _httpService.Get<ServiceResponse<string>>(url);
            return result;
        }
        #endregion
        //User Dashbord V2
        #region Create Phishing Campaign
        public async Task<ServiceResponse<string>> CreatePhishingCampaignV2(PhishingCampaignDTO data)
        {
            string url = PhishingUrl.CreatePhishingCampaignV2;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
        #endregion
        #region Get Phishing Risk History
        public async Task<ServiceResponse<RiskHistoryDTO>> GetPhishingRiskHistory()
        {
            string url = PhishingUrl.GetPhishingRiskHistory;
            var result = await _httpService.Get<ServiceResponse<RiskHistoryDTO>>(url);
            return result;
        }
        #endregion
        #region GetAllPhishingCampaigns
        public async Task<ServiceResponse<List<PhishingCampaignTableDTO>>> GetAllPhishingCampaignsV2()
        {
            string url = PhishingUrl.GetAllPhishingCampaignsV2;
            var result = await _httpService.Get<ServiceResponse<List<PhishingCampaignTableDTO>>>(url);
            return result;
        }
        #endregion
        #region GetAllPhishingCampaigns
        public async Task<ServiceResponse<CampaignsProgressDTO>> GetPhishingCampaignsProgress()
        {
            string url = PhishingUrl.GetPhishingCampaignsProgress;
            var result = await _httpService.Get<ServiceResponse<CampaignsProgressDTO>>(url);
            return result;
        }
        #endregion
        #region Get user phishing reports by campaign id
        public async Task<List<UserPhishingReport>> GetPhishingReportsByCampaignId(string Id)
        {
            string url = PhishingUrl.GetPhishingReportsByCampaignId + Id;
            var result = await _httpService.Get<ServiceResponse<List<UserPhishingReport>>>(url);
            return result.Data;
        }
        #endregion
        #region Get user phishing reports by campaign id
        public async Task<List<PhishingCampaignHistory>> GetPhishingHistoryByCampaignId(string Id)
        {
            string url = PhishingUrl.GetPhishingHistoryByCampaignId + Id;
            var result = await _httpService.Get<ServiceResponse<List<PhishingCampaignHistory>>>(url);
            return result.Data;
        }
        #endregion
        #region Get phishing campaign details 
        public async Task<PhishingCampaignReportDTO> GetPhishingCampaignDetailsById(string Id)
        {
            string url = PhishingUrl.GetPhishingCampaignDetailsById + Id;
            var result = await _httpService.Get<ServiceResponse<PhishingCampaignReportDTO>>(url);
            return result.Data;
        }
        #endregion
        #region Get single phishing campaign graph data 
        public async Task<RiskHistoryDTO> GetSinglePhishingCampaignGraphDataById(string Id)
        {
            string url = PhishingUrl.GetSinglePhishingCampaignGraphDataById + Id;
            var result = await _httpService.Get<ServiceResponse<RiskHistoryDTO>>(url);
            return result.Data;
        }
		#endregion
		#region PhishingCampaignDetailPage Services 
		public async Task<PhishingCampaignReportDTO> GetPhishingCampaignHistoryDetailsById(string Id)
        {
            string url = PhishingUrl.GetPhishingCampaignHistoryDetailsById + Id;
            var result = await _httpService.Get<ServiceResponse<PhishingCampaignReportDTO>>(url);
            return result.Data;
        }
        public async Task<RiskHistoryDTO> GetSinglePhishingCampaignHistoryGraphDataById(string Id)
        {
            string url = PhishingUrl.GetSinglePhishingCampaignHistoryGraphDataById + Id;
            var result = await _httpService.Get<ServiceResponse<RiskHistoryDTO>>(url);
            return result.Data;
        }
        public async Task<PhishingUserReportOverviewDTO> GetPhishingCampaignHistoryUserReoprtsOverviewById(string Id)
        {
            string url = PhishingUrl.GetPhishingCampaignHistoryUserReoprtsOverviewById + Id;
            var result = await _httpService.Get<ServiceResponse<PhishingUserReportOverviewDTO>>(url);
            return result.Data;
        }
		public async Task<List<UserPhishingReport>> GetPhishingHistoryUserReportListById(string Id)
		{
			string url = PhishingUrl.GetPhishingHistoryUserReportListById + Id;
			var result = await _httpService.Get<ServiceResponse<List<UserPhishingReport>>>(url);
			return result.Data;
		}
		public async Task<ServiceResponse<string>> DeletePhishingCampaignById(long Id)
		{
			string url = PhishingUrl.DeletePhishingCampaignById + Id;
			var result = await _httpService.Delete<ServiceResponse<string>>(url);
			return result;
		}
		#endregion
		#region Get Phishing Campaign By Id 
		public async Task<ServiceResponse<PhishingCampaignDTO>> GetPhishingCampaignById(string Id)
		{
			string url = PhishingUrl.GetPhishingCampaignById + Id;
			var result = await _httpService.Get<ServiceResponse<PhishingCampaignDTO>>(url);
			return result;
		}
        #endregion
        #region Update Phishing Campaign
        public async Task<ServiceResponse<string>> UpdatePhishingCampaignV2(PhishingCampaignDTO data)
        {
            string url = PhishingUrl.UpdatePhishingCampaignV2;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
        #endregion
        #region Clone Phishing Campaign
        public async Task<ServiceResponse<string>> ClonePhishingCampaignV2(PhishingCampaignDTO data)
        {
            string url = PhishingUrl.ClonePhishingCampaignV2;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
		#endregion
		#region Update Phishing Campaign Status
        public async Task<ServiceResponse<string>> UpdatePhishingCampaignStatus(string Id)
        {
            string url = PhishingUrl.UpdatePhishingCampaignStatus + Id;
            var result = await _httpService.Get<ServiceResponse<string>>(url);
            return result;
        }
        #endregion
		#region Get Phishing Browser Data
		public async Task<ServiceResponse<BrowserDTO>> GetUserPhishingBroswerData()
        {
            string url = PhishingUrl.GetUserPhishingBroswerData;
            var result = await _httpService.Get<ServiceResponse<BrowserDTO>>(url);
            return result;
        }
        #endregion
    }
}
