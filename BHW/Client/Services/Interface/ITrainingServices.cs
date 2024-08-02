using BHW.Common.DTO.DashboardDTO;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface ITrainingServices
    {
        //Create Campaign Page Services
        Task<ServiceResponse<string>> CreateTrainingCampaignV2(TrainingCampaignV2 data);
        //Training Campaign Page
        Task<ServiceResponse<List<TrainingCampaignDTO>>> GetAllTrainingCampaignsV2();
        //Training campaign Report Page
        Task<ServiceResponse<TrainingCampaignDetailsDTO>> GetTrainingCampaignAnalyticsById(string Id);
        Task<ServiceResponse<RiskHistoryDTO>> GetTrainingCampaignGraphDataById(string Id);
        Task<ServiceResponse<List<UserTrainingReport>>> GetAllUserTrainingReportsByRowId(string Id);
        Task<ServiceResponse<TrainingCampaignV2>> GetTrainingCampaignV2ById(string Id);

        Task<ServiceResponse<string>> UpdateTrainingCampaignV2(TrainingCampaignV2 data);
        Task<ServiceResponse<string>> CloneTrainingCampaignV2(TrainingCampaignV2 data);



    }
}
