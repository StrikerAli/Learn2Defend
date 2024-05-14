using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
using TrainingURL = BHW.QueryResource.APIUrls.TrainingUrls;
namespace BHW.Client.Services
{
    public class TrainingVideoService  : ITrainingVideoService
    {
        private IHttpService _httpService;
        public TrainingVideoService(IHttpService httpService)
        {
            _httpService = httpService;
        }
        public async Task<ServiceResponse<string>> SaveVideoCategory(VideoCategoryDTO categoryDTO)
        {
            string url = APIURL.SaveVideoCategoryUrl;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, categoryDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateVideoCategory(VideoCategoryDTO categoryDTO)
        {
            string url = APIURL.UpdateVideoCategoryUrl;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, categoryDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteVideoCategory(int Id)
        {
            string url = APIURL.DeleteVideoCategoryByIdUrl + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<VideoCategoryDTO>> GetVideoCategoryList()
        {
            string url = APIURL.GetAllVideoCategoriesListUrl;
            ServiceResponse<List<VideoCategoryDTO>> response =await _httpService.Get<ServiceResponse<List<VideoCategoryDTO>>>(url);
            return response.Data;
        }
        public async Task<List<TrainingCategoryDTO>> GetAllTrainingCategoriesList()
        {
            string url = TrainingURL.GetAllTrainingCategoriesList;
            ServiceResponse<List<TrainingCategoryDTO>> response = await _httpService.Get<ServiceResponse<List<TrainingCategoryDTO>>>(url);
            return response.Data;
        }
        public async Task<ServiceResponse<string>> SaveTrainingVideo(VideoDTO videoDTO)
        {
            string url = APIURL.SaveTrainingVideoUrl;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, videoDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateTrainingVideo(VideoDTO videoDTO)
        {
            string url = APIURL.UpdateTrainingVideoUrl;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, videoDTO);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteTrainingVideo(int Id)
        {
            string url = APIURL.DeleteTrainingVideoByIdUrl + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<VideoDTO>> GetTrainingVideoList()
        {
            string url = APIURL.GetAllTrainingVideosList;
            ServiceResponse<List<VideoDTO>> response = await _httpService.Get<ServiceResponse<List<VideoDTO>>>(url);
            return response.Data;
        }
        public async Task<ServiceResponse<VideoDTO>> GetVimeoVideoDetailById(long Id)
        {
            string url = APIURL.GetVimeoVideoDetailById+Id;
            ServiceResponse<VideoDTO> response = await _httpService.Get<ServiceResponse<VideoDTO>>(url);
            return response;
        }
        #region Employee Training Portal
        public async Task<ServiceResponse<List<VideoDTO>>> GetAllTrainingVideosByUniqueId(string uniqueId)
        {
            string url = APIURL.GetAllTrainingVideosByUniqueId + uniqueId;
            ServiceResponse<List<VideoDTO>> response = await _httpService.Get<ServiceResponse<List<VideoDTO>>>(url);
            return response;
        }
        public async Task<List<VideoDTO>> GetAllTrainingVideosByCategoryId(int id)
        {
            string url = APIURL.GetAllTrainingVideosByCategoryId + id;
            ServiceResponse<List<VideoDTO>> response = await _httpService.Get<ServiceResponse<List<VideoDTO>>>(url);
            return response.Data;
        }
        public async Task<ServiceResponse<AdminCourseDTO>> GetAdminCourseByUniqueId(string uniqueId)
        {
            string url = APIURL.GetAdminCourseByUniqueId + uniqueId;
            ServiceResponse<AdminCourseDTO> response = await _httpService.Get<ServiceResponse<AdminCourseDTO>>(url);
            return response;
        }
        public async Task<ServiceResponse<TrainingRecord>> GetUserCourseRecordByUniqueId(string uniqueId)
        {
            string url = APIURL.GetUserCourseRecordByUniqueId + uniqueId;
            ServiceResponse<TrainingRecord> response = await _httpService.Get<ServiceResponse<TrainingRecord>>(url);
            return response;
        }
        public async Task<ServiceResponse<string>> SaveEmployeeCourseRecord(TrainingRecordDTO record)
        {
            string url = APIURL.SaveEmployeeCourseRecord;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url,record);
            return response;
        }
        #endregion
        #region Admin Training Section
        public async Task<ServiceResponse<List<TrainingRecord>>> GetAllUserTrainingRecordByUniqueId(string uniqueId)
        {
            string url = APIURL.GetAllUserTrainingRecordByUniqueId + uniqueId;
            ServiceResponse<List<TrainingRecord>> response = await _httpService.Get<ServiceResponse<List<TrainingRecord>>>(url);
            return response;
        }

        public async Task<List<AdminCourseDTO>> GetAllTrainingCampaigns()
        {
            string url = APIURL.GetAllTrainingCampaigns;
            ServiceResponse<List<AdminCourseDTO>> response = await _httpService.Get<ServiceResponse<List<AdminCourseDTO>>> (url);
            return response.Data;
        }

        public async Task<ServiceResponse<string>> DeleteAdminTrainingCampaignById(int id)
        {
            string url = APIURL.DeleteAdminTrainingCampaignById + id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        #endregion
    }
}
