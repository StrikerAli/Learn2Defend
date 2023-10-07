using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Server.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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

        [HttpGet("GetAllTrainingVideosByCategoryId")]
        public ServiceResponse<List<VideoDTO>> GetAllTrainingVideosByCategoryId(int id)
        {
            ServiceResponse<List<VideoDTO>> response = new ServiceResponse<List<VideoDTO>>();
            try
            {
                var list = _unitOfWork.TrainingVideoRepository.GetAll().Where(x => x.VideoCategoryId == id);
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.Select(x => new VideoDTO
                    {
                        Id = (int)x.Id,
                        VideoCategoryId = x.VideoCategoryId,
                        VideoTitle = x.VideoTitle,
                        VideoDescription = x.VideoDescription,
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
                response.Message = ex.Message;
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
                                 TimeDuration = v.TimeDuration,
                                 PlanType = v.PlanType,
                                 CategoryName = c.Title

                             }).ToList();

            return response;
        }
        [HttpGet("GetVideoWatchedTimeByVideoId")]
        public async Task<ServiceResponse<VideoDTO>> GetVideoWatchedTimeByVideoId(long Id)
        {
            ServiceResponse<VideoDTO> response = new ServiceResponse<VideoDTO>();
            try
            {
                var details = await _vimeoServices.GetVideoWatchedTimeById(Id);
                response.Message = "Error! The requested video couldn't be found.";
                if (details != null)
                {

                    response.Success = true;
                    response.Message = "Vimeo video details";
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }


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
                var course = _unitOfWork.AdminCourseRepository.GetAll().FirstOrDefault(x => x.CourseUniqueId == uniqueId);
                if (course != null)
                {
                    var list = _unitOfWork.TrainingVideoRepository.GetAll().Where(x => x.VideoCategoryId == course.CategoryId && x.Id == course.VideoId);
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
                        ExpiryDate = course.ExpiryDate,
                        AllowSubmission = course.AllowSubmission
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
        public async Task<ServiceResponse<TrainingRecord>> GetUserCourseRecordByUniqueId(string uniqueId)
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
                    record.IsClick = true;
                    var result = await _unitOfWork.TrainingRecordRepository.Update(record);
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
        public async Task<ServiceResponse<string>> SaveEmployeeCourseRecord(TrainingRecordDTO record)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (record != null)
                {
                    TrainingRecord training = new TrainingRecord()
                    {
                        EmployeeId = record.EmployeeId,
                        EmployeeEmail = record.EmployeeEmail,
                        FullName = record.FullName,
                        CourseUniqueId = record.CourseUniqueId,
                        UserUniqueId = record.UserUniqueId,
                        AdminId = record.AdminId,
                        VimeoId = record.VimeoId,
                        CourseVideoTime = record.CourseVideoTime,
                        WatchedTime = record.WatchedTime,
                        IsWatched = record.IsWatched,
                        Remarks = record.Remarks,
                        CourseSubmitDate = DateTime.Now
                    };
                    var result = await _unitOfWork.TrainingRecordRepository.Add(training);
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

        #region Admin Training Section
        [HttpGet("GetAllUserTrainingRecordByUniqueId")]
        public ServiceResponse<List<TrainingRecord>> GetAllUserTrainingRecordByUniqueId(string uniqueId)
        {
            ServiceResponse<List<TrainingRecord>> response = new ServiceResponse<List<TrainingRecord>>();
            try
            {
                var record = _unitOfWork.TrainingRecordRepository.GetAll().Where(x => x.CourseUniqueId == uniqueId).OrderByDescending(x => x.DateCreated).ToList();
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

        [HttpGet("GetAllTrainingCampaigns")]
        public async Task<ActionResult<ServiceResponse<List<AdminCourseDTO>>>> GetAllTrainingCampaigns()
        {
            ServiceResponse<List<AdminCourseDTO>> response = new ServiceResponse<List<AdminCourseDTO>>();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var quizList = _unitOfWork.AdminCourseRepository.GetAll().ToList();
                var categories = _unitOfWork.VideoCategoryRepository.GetAll().ToList();
                var videos = _unitOfWork.TrainingVideoRepository.GetAll().ToList(); 
                var createQuizList = quizList.Where(x => x.AdminUserID == userId).OrderByDescending(x => x.DateCreated).ToList();
                response.Message = "Record not found";
                if (createQuizList.Count() > 0)
                {
                    response.Data = (from q in createQuizList
                                     join c in categories
                                     on q.CategoryId equals c.Id
                                     join v in videos
                                     on q.VideoId equals v.Id
                                     select new AdminCourseDTO
                                     {
                                         Id = q.Id,
                                         CourseUniqueId = q.CourseUniqueId,
                                         AdminUserID = q.AdminUserID,
                                          CategoryId = q.CategoryId,
                                          CategoryName = c.Title,
                                          VideoId =(int)q.VideoId,
                                          VideoTitle = v.VideoTitle,
                                          ExpiryDate = q.ExpiryDate,
                                     }).ToList();
                    response.Success = true;
                    response.Message = "Admin training campaigns list";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Error! something went wrong";
            }
            return response;
        }

        [HttpDelete("DeleteAdminTrainingCampaignById")]
        public async Task<ServiceResponse<string>> DeleteAdminTrainingCampaignById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.AdminCourseRepository.Delete(Id);
                    response.Message = "Record not deleted.";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Training campaign deleted successfully.";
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
        #endregion
        #region Training Analytics
        #region Quiz Analytics
        [HttpGet("GetTrainingAnalyticsById")]
        public async Task<ServiceResponse<AnalyticsModel>> GetTrainingAnalyticsById(string id)
        {
            ServiceResponse<AnalyticsModel> response = new ServiceResponse<AnalyticsModel>();
            try
            {
                var course = _unitOfWork.AdminCourseRepository.GetAll(x => x.CourseUniqueId == id).FirstOrDefault();
                var users = _unitOfWork.TrainingRecordRepository.GetAll(x => x.CourseUniqueId == id).ToList();
                var adminNotifications = _unitOfWork.AdminNotificationRepository.GetAll(x => x.CampaignUniqueId == id).ToList();
                var notifyTypes = _unitOfWork.NotifyTypeRepository.GetAll();
                response.Message = "Campagn Analytics not found.";
                if (course != null )
                {
                    var notifyScheduleList = (from x in adminNotifications
                                              join y in notifyTypes
                                              on x.NotifyTypeId equals y.Id
                                              select new NotifyScheduleModel
                                              {
                                                  NotifyTypeName = y.Name,
                                                  StartDate = x.DateCreated.ToString(),
                                                  EndDate = x.EndDate.ToString()
                                              }).ToList();
                    response.Data = new AnalyticsModel()
                    {
                        StartDate = course.StartDate.ToString(),
                        EndDate = course.ExpiryDate.ToString(),
                        Enrolled = users.Count,
                        NotifyScheduleList = notifyScheduleList
                    };
                    response.Success = true;
                    response.Message = "Campain Analytics Data.";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
            }
            return response;
        }
        #endregion
        #endregion
        #region Marked Training As Clicked
        [HttpPost("MarkUserTrainingRecordsAsClicked")]
        public async Task<ServiceResponse<string>> MarkUserTrainingRecordsAsClicked(string userId)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                var userQuiz = _unitOfWork.TrainingRecordRepository.GetAll().FirstOrDefault(x => x.UserUniqueId == userId);
                if (userQuiz != null)
                {
                   
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error!" + ex.Message;
                response.Exception = ex.Message;
            }
            return response;
        }

        #endregion
    }
}
