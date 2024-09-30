using BHW.Common.AdminModels;
using BHW.Common.DTO.CommonDTO;
using BHW.Common.DTO.DashboardDTO;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface IPhishingServices
    {
        Task<ServiceResponse<string>> SavePhishingCategory(PhishingCategoryDTO categoryDTO);
        Task<ServiceResponse<string>> UpdatePhishingCategory(PhishingCategoryDTO categoryDTO);
        Task<ServiceResponse<string>> DeletePhishingCategory(int Id);
        Task<List<PhishingCategoryDTO>> GetPhishingCategoryList();
        Task<ServiceResponse<string>> SaveEmailTemplate(EmailTemplateDTO categoryDTO);
        Task<ServiceResponse<string>> UpdateEmailTemplate(EmailTemplateDTO categoryDTO);
        Task<ServiceResponse<string>> DeleteEmailTemplate(int Id);
        Task<List<EmailTemplateDTO>> GetEmailTemplateList();
        Task<List<EmailTemplateDTO>> GetNotificationTemplateList();
        Task<List<EmailTemplateDTO>> GetEmailTemplatesByCategoryId(int id);
        Task<List<EmailTemplateDTO>> GetAllEmailTemplatesByNotifyTypeId(int id);
        Task<ServiceResponse<List<DeliveryStatus>>> SaveAdminPhishing(AdminPhishingDTO phishingDTO);
        Task<ServiceResponse<string>> TrackUserPhishingLink(string phishingId, string userId,string browser);
        Task<List<AdminPhishingDTO>> GetAdminPhishingCampaignList();
        Task<ServiceResponse<string>> DeleteAdminPhishingCampaign(int id);
        Task<List<PhishingRecord>> GetPhishingRecordByPhishingId(string id);
        Task<ServiceResponse<string>> SavePhishingDomain(PhishingDomainDTO domainDTO);
        Task<ServiceResponse<string>> UpdatePhishingDomain(PhishingDomainDTO domainDTO);
        Task<ServiceResponse<string>> DeletePhishingDomain(int Id);
        Task<List<PhishingDomainDTO>> GetPhishingDomainList();
        Task<ServiceResponse<string>> SaveRootDomain(RootDomainDTO domainDTO);
        Task<ServiceResponse<string>> UpdateRootDomain(RootDomainDTO domainDTO);
        Task<ServiceResponse<string>> DeleteRootDomain(int Id);
        Task<List<RootDomainDTO>> GetRootDomainList();
        Task<ServiceResponse<PhishingAnalyticsData>> GetPhishingAnalyticsById(string id);
        Task<ServiceResponse<string>> SendPhishingEmailToAdmin(int id);
        //Dashboard V2
        Task<ServiceResponse<RiskHistoryDTO>> GetPhishingRiskHistory();
		Task<ServiceResponse<string>> CreatePhishingCampaignV2(PhishingCampaignDTO data);
        Task<ServiceResponse<List<PhishingCampaignTableDTO>>> GetAllPhishingCampaignsV2();
        Task<ServiceResponse<CampaignsProgressDTO>> GetPhishingCampaignsProgress();
        Task<List<UserPhishingReport>> GetPhishingReportsByCampaignId(string Id);
        Task<List<PhishingCampaignHistory>> GetPhishingHistoryByCampaignId(string Id);
        Task<PhishingCampaignReportDTO> GetPhishingCampaignDetailsById(string Id);
        Task<RiskHistoryDTO> GetSinglePhishingCampaignGraphDataById(string Id);
        Task<PhishingCampaignReportDTO> GetPhishingCampaignHistoryDetailsById(string Id);
        Task<RiskHistoryDTO> GetSinglePhishingCampaignHistoryGraphDataById(string Id);
        Task<PhishingUserReportOverviewDTO> GetPhishingCampaignHistoryUserReoprtsOverviewById(string Id);
        Task<List<UserPhishingReport>> GetPhishingHistoryUserReportListById(string Id);
        Task<ServiceResponse<string>> DeletePhishingCampaignById(long Id);
        Task<ServiceResponse<PhishingCampaignDTO>> GetPhishingCampaignById(string Id);
        Task<ServiceResponse<string>> UpdatePhishingCampaignV2(PhishingCampaignDTO data);
        Task<ServiceResponse<string>> ClonePhishingCampaignV2(PhishingCampaignDTO data);
		Task<ServiceResponse<string>> UpdatePhishingCampaignStatus(string Id);
		Task<ServiceResponse<BrowserDTO>> GetUserPhishingBroswerData();
    }
}
