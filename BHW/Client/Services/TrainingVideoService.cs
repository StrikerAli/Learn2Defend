using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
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
    }
}
