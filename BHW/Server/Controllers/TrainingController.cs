using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Server.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BHW.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TrainingController : ControllerBase
    {
        private readonly ILogger<QuizController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly VimeoServices _vimeoServices;
        public TrainingController(IUnitOfWork unitOfWork, ILogger<QuizController> logger, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _config = config;
            _vimeoServices = new VimeoServices(_config);
        }
        #region Video Category

        [HttpPost("SaveVideoCategory")]
        public async Task<ServiceResponse<string>> SaveVideoCategory(VideoCategoryDTO categoryDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (categoryDTO != null)
                {
                    VideoCategory category = new VideoCategory() { Title = categoryDTO.Title };
                    var result = await _unitOfWork.VideoCategoryRepository.Add(category);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Video category added successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpPut("UpdateVideoCategory")]
        public async Task<ServiceResponse<string>> UpdateVideoCategory(VideoCategoryDTO categoryDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (categoryDTO != null)
                {
                    var categoryData = _unitOfWork.VideoCategoryRepository.GetAll().FirstOrDefault(x => x.Id == categoryDTO.Id);
                    categoryData.Title = categoryDTO.Title;
                    var result = await _unitOfWork.VideoCategoryRepository.Update(categoryData);
                    response.Message = "Record not updated";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Video category updated successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteVideoCategoryById")]
        public async Task<ServiceResponse<string>> DeleteVideoCategoryById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.VideoCategoryRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Video category deleted successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetAllVideoCategoriesList")]
        public ServiceResponse<List<VideoCategoryDTO>> GetAllVideoCategoriesList()
        {
            ServiceResponse<List<VideoCategoryDTO>> response = new ServiceResponse<List<VideoCategoryDTO>>();
            try
            {
                var list = _unitOfWork.VideoCategoryRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.Select(x => new VideoCategoryDTO()
                    {
                        Id = (int)x.Id,
                        Title = x.Title,
                    }).ToList();
                    response.Success = true;
                    response.Message = "Video Category List.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion
        #region Training Videos
        [HttpPost("SaveTrainingVideo")]
        public async Task<ServiceResponse<string>> SaveTrainingVideo(VideoDTO videoDto)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (videoDto != null)
                {
                    Video video = new Video()
                    {
                        VideoCategoryId = videoDto.VideoCategoryId,
                        VideoLink = videoDto.VideoLink,
                        VideoTitle = videoDto.VideoTitle,
                        VideoDescription = videoDto.VideoDescription,
                        TimeDuration = videoDto.TimeDuration,
                        PlanType = videoDto.PlanType,
                    };
                    var result = await _unitOfWork.TrainingVideoRepository.Add(video);
                    response.Message = "Record not added.";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Training video added successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpPut("UpdateTrainingVideo")]
        public async Task<ServiceResponse<string>> UpdateTrainingVideo(VideoDTO videoDto)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (videoDto != null)
                {
                    var videoData = _unitOfWork.TrainingVideoRepository.GetAll().FirstOrDefault(x => x.Id == videoDto.Id);
                    videoData.VideoCategoryId = videoDto.VideoCategoryId;
                    videoData.VideoTitle = videoDto.VideoTitle;
                    videoData.VideoDescription = videoDto.VideoDescription;
                    videoData.PlanType = videoDto.PlanType;
                    var result = await _unitOfWork.TrainingVideoRepository.Update(videoData);
                    response.Message = "Record not updated.";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Training video updated successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteTrainingVideoById")]
        public async Task<ServiceResponse<string>> DeleteTrainingVideoById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.TrainingVideoRepository.Delete(Id);
                    response.Message = "Record not deleted.";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Training video deleted successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetAllTrainingVideosList")]
        public ServiceResponse<List<VideoDTO>> GetAllTrainingVideosList()
        {
            ServiceResponse<List<VideoDTO>> response = new ServiceResponse<List<VideoDTO>>();
            try
            {
                var list = _unitOfWork.TrainingVideoRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    var categoryList = _unitOfWork.VideoCategoryRepository.GetAll();
                    response.Data = (from v in list
                                     join c in categoryList
                                     on v.VideoCategoryId equals c.Id
                                     select new VideoDTO
                                     {
                                         Id = (int)v.Id,
                                         VimeoId = v.VimeoId,
                                         VideoTitle = v.VideoTitle,
                                         VideoDescription = v.VideoDescription,
                                         VideoLink = v.VideoLink,
                                         TimeDuration = v.TimeDuration,
                                         PlanType = v.PlanType,
                                         CategoryName = c.Title

                                     }).ToList();
                    response.Success = true;
                    response.Message = "Training videos List.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion
        #region Vimeo Services
        [HttpGet("GetVideoDetailsByVideoId")]
        public async Task<ServiceResponse<VideoDTO>> GetVideoDetailsByVideoId(long Id)
        {
            ServiceResponse<VideoDTO> response = new ServiceResponse<VideoDTO>();
            try
            {
                var details = await _vimeoServices.GetVideoInformationAsync(Id);
                response.Message = "Error! The requested video couldn't be found.";
                if (details.VimeoId != null)
                {
                    response.Data = details;
                    response.Success = true;
                    response.Message = "Vimeo video details";
                }
            }
            catch (Exception ex)
            {
               response.Message=ex.Message; 
            }
            
           
            return response;
        }
        [HttpGet("GetAllVimeoVideos")]
        public async Task<ServiceResponse<List<VideoDTO>>> GetAllVimeoVideos()
        {
            ServiceResponse<List<VideoDTO>> response = new ServiceResponse<List<VideoDTO>>();
            var list = _unitOfWork.TrainingVideoRepository.GetAll();
            var vimeoList = await _vimeoServices.GetVideoListAsync();
            foreach (var item in vimeoList)
            {
                var check = list.Any(x => x.VimeoId == item.VimeoId);
                if (!check)
                {
                    Video video = new Video()
                    {
                        VimeoId = item.VimeoId,
                        VideoTitle = item.VideoTitle,
                        VideoDescription = item.VideoDescription,
                        VideoLink = item.VideoLink,
                        TimeDuration = item.TimeDuration
                    };
                  await _unitOfWork.TrainingVideoRepository.Add(video);
                }
            }
            var videoList = _unitOfWork.TrainingVideoRepository.GetAll();
            var categoryList = _unitOfWork.VideoCategoryRepository.GetAll();
            response.Data = (from v in videoList
                             join c in categoryList
                             on v.VideoCategoryId equals c.Id
                             select new VideoDTO
                             {
                                Id = (int)v.Id,
                                VimeoId = v.VimeoId,
                                VideoTitle = v.VideoTitle,
                                VideoDescription = v.VideoDescription,
                                VideoLink = v.VideoLink,
                                TimeDuration= v.TimeDuration,
                                PlanType = v.PlanType,
                                CategoryName = c.Title

                             }).ToList();
            
            return response;
        }
        #endregion
        #region Take Training
        [AllowAnonymous]
        [HttpGet("GetAllTrainingVideosByUniqueId")]
        public ServiceResponse<List<VideoDTO>> GetAllTrainingVideosByUniqueId(string uniqueId)
        {
            ServiceResponse<List<VideoDTO>> response = new ServiceResponse<List<VideoDTO>>();
            try
            {
                var course = _unitOfWork.AdminCourseRepository.GetAll().FirstOrDefault(x=> x.CourseUniqueId == uniqueId);
                if (course != null)
                {
                    var list = _unitOfWork.TrainingVideoRepository.GetAll().Where(x=> x.VideoCategoryId == course.CategoryId);
                    response.Message = "Record not found";
                    if (list.Count() > 0)
                    {
                        var categoryList = _unitOfWork.VideoCategoryRepository.GetAll();
                        response.Data = (from v in list
                                         join c in categoryList
                                         on v.VideoCategoryId equals c.Id
                                         select new VideoDTO
                                         {
                                             Id = (int)v.Id,
                                             VimeoId = v.VimeoId,
                                             VideoTitle = v.VideoTitle,
                                             VideoDescription = v.VideoDescription,
                                             VideoLink = v.VideoLink,
                                             TimeDuration = v.TimeDuration,
                                             PlanType = v.PlanType,
                                             CategoryName = c.Title

                                         }).ToList();
                        response.Success = true;
                        response.Message = "Training videos List.";
                    }
                }
               
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [AllowAnonymous]
        [HttpGet("GetAdminCourseByUniqueId")]
        public ServiceResponse<AdminCourseDTO> GetAdminCourseByUniqueId(string uniqueId)
        {
            ServiceResponse<AdminCourseDTO> response = new ServiceResponse<AdminCourseDTO>();
            try
            {
                var course = _unitOfWork.AdminCourseRepository.GetAll().FirstOrDefault(x => x.CourseUniqueId == uniqueId);
                response.Message = "Record not found";
                if (course != null)
                {
                    response.Success = true;
                    response.Data = new AdminCourseDTO()
                    {
                        CourseUniqueId = course.CourseUniqueId,
                        AdminUserID = course.AdminUserID,
                        ExpiryDate = course.ExpiryDate
                    };
                }

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [AllowAnonymous]
        [HttpGet("GetUserCourseRecordByUniqueId")]
        public ServiceResponse<TrainingRecord> GetUserCourseRecordByUniqueId(string uniqueId)
        {
            ServiceResponse<TrainingRecord> response = new ServiceResponse<TrainingRecord>();
            try
            {
                var record = _unitOfWork.TrainingRecordRepository.GetAll().FirstOrDefault(x => x.UserUniqueId == uniqueId);
                response.Message = "Record not found";
                if (record != null)
                {
                    response.Success = true;
                    response.Data = record;
                }

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [AllowAnonymous]
        [HttpPost("SaveEmployeeCourseRecord")]
        public async Task<ServiceResponse<string>> SaveEmployeeCourseRecord(TrainingRecord record)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (record != null)
                {
                    var result = await _unitOfWork.TrainingRecordRepository.Add(record);
                    response.Message = "Training record not added.";
                    if (result.Success)
                    {
                        response.Message = "Employee training record added.";
                        response.Success = true;
                    }
                }
            }
            catch (Exception ex)
            {

                response.Success = false;
                response.Message = "Error! Something went wrong";
                response.Exception = ex.Message;
            }
            
            return response;
        }
        #endregion
    }
}
