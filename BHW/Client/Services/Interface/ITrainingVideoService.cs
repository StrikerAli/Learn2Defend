using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface ITrainingVideoService
    {
        Task<ServiceResponse<string>> SaveVideoCategory(VideoCategoryDTO categoryDTO);
        Task<ServiceResponse<string>> UpdateVideoCategory(VideoCategoryDTO categoryDTO);
        Task<ServiceResponse<string>> DeleteVideoCategory(int Id);
        Task<List<VideoCategoryDTO>> GetVideoCategoryList();
        Task<List<TrainingCategoryDTO>> GetAllTrainingCategoriesList();
        Task<ServiceResponse<string>> SaveTrainingVideo(VideoDTO videoDTO);
        Task<ServiceResponse<string>> UpdateTrainingVideo(VideoDTO videoDTO);
        Task<ServiceResponse<string>> DeleteTrainingVideo(int Id);
        Task<List<VideoDTO>> GetTrainingVideoList();
        Task<ServiceResponse<VideoDTO>> GetVimeoVideoDetailById(long Id);
        Task<ServiceResponse<List<VideoDTO>>> GetAllTrainingVideosByUniqueId(string uniqueId);
        Task<List<VideoDTO>> GetAllTrainingVideosByCategoryId(int id);
        Task<ServiceResponse<AdminCourseDTO>> GetAdminCourseByUniqueId(string uniqueId);
        Task<ServiceResponse<TrainingRecord>> GetUserCourseRecordByUniqueId(string uniqueId);
        Task<ServiceResponse<string>> SaveEmployeeCourseRecord(TrainingRecordDTO record);
        Task<ServiceResponse<List<TrainingRecord>>> GetAllUserTrainingRecordByUniqueId(string uniqueId);
        Task<List<AdminCourseDTO>> GetAllTrainingCampaigns();
        Task<ServiceResponse<string>> DeleteAdminTrainingCampaignById(int id);
    }
}
