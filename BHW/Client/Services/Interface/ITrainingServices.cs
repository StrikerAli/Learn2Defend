using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface ITrainingServices
    {
        Task<ServiceResponse<string>> CreateTrainingCampaignV2(TrainingCampaignV2 data);
        Task<ServiceResponse<List<TrainingCampaignV2>>> GetAllTrainingCampaignsV2();
    }
}
