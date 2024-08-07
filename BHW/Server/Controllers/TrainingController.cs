using AutoMapper;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.DashboardDTO;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.Enum;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Common.StaticFunctions;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Server.Utility;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
using Template = BHW.QueryResource.Common.Templates;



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
        private readonly IMapper _mapper;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IRecurringJobManager _recurringJobManager;
        private readonly HangfireServices _hangfireServices;
        public TrainingController(
            IUnitOfWork unitOfWork,
            ILogger<QuizController> logger,
            IConfiguration config,
            IMapper mapper,
            IBackgroundJobClient backgroundJobClient,
            IRecurringJobManager recurringJobManager
            )
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _config = config;
            _mapper = mapper;
            _vimeoServices = new VimeoServices(_config);
            _backgroundJobClient = backgroundJobClient;
            _recurringJobManager = recurringJobManager;
            _hangfireServices = new HangfireServices(_backgroundJobClient, _recurringJobManager, _unitOfWork, _config);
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
                    var categoryData = await _unitOfWork.VideoCategoryRepository.GetFirst(x => x.Id == categoryDTO.Id);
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
        [HttpPut("SaveUpdateTrainingCategory")]
        public async Task<ServiceResponse<string>> SaveUpdateTrainingCategory(TrainingCategoryDTO req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                TrainingCategory category = new();
                if (req != null)
                {
                    if (req.Id == 0)
                    {
                        _mapper.Map(req, category);
                        var result = await _unitOfWork.TrainingCategoryRepository.Add(category);
                        response.Success = true;
                        response.Message = "Record saved successfully";
                    }
                    else
                    {
                        var categoryData = await _unitOfWork.TrainingCategoryRepository.GetFirst(x => x.Id == req.Id);
                        categoryData.Name = req.Name;
                        categoryData.IsAssessment = req.IsAssessment;
                        var result = await _unitOfWork.TrainingCategoryRepository.Update(categoryData);
                    }
                    response.Message = "Record updated successfully";
                    response.Success = true;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Something went wrong.";
                response.Exception = ex.Message;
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
        public async Task<ServiceResponse<List<VideoCategoryDTO>>> GetAllVideoCategoriesList()
        {
            ServiceResponse<List<VideoCategoryDTO>> response = new ServiceResponse<List<VideoCategoryDTO>>();
            try
            {
                var list = await _unitOfWork.VideoCategoryRepository.GetAll();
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
        [HttpGet("GetAllTrainingCategoriesList")]
        public async Task<ServiceResponse<List<TrainingCategoryDTO>>> GetAllTrainingCategoriesList()
        {
            ServiceResponse<List<TrainingCategoryDTO>> response = new();
            response.Data = new();
            try
            {
                var list = await _unitOfWork.TrainingCategoryRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    _mapper.Map(list, response.Data);
                    response.Success = true;
                    response.Message = "Training Category List.";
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
                    var videoData = await _unitOfWork.TrainingVideoRepository.GetFirst(x => x.Id == videoDto.Id);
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
        public async Task<ServiceResponse<List<VideoDTO>>> GetAllTrainingVideosList()
        {
            ServiceResponse<List<VideoDTO>> response = new ServiceResponse<List<VideoDTO>>();
            try
            {
                var list = await _unitOfWork.TrainingVideoRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    var categoryList = await _unitOfWork.VideoCategoryRepository.GetAll();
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
        public async Task<ServiceResponse<List<VideoDTO>>> GetAllTrainingVideosByCategoryId(int id)
        {
            ServiceResponse<List<VideoDTO>> response = new ServiceResponse<List<VideoDTO>>();
            try
            {
                var list = await _unitOfWork.TrainingVideoRepository.GetAll(x => x.VideoCategoryId == id);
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
            var list = await _unitOfWork.TrainingVideoRepository.GetAll();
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
            var videoList = await _unitOfWork.TrainingVideoRepository.GetAll();
            var categoryList = await _unitOfWork.VideoCategoryRepository.GetAll();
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
        public async Task<ServiceResponse<List<VideoDTO>>> GetAllTrainingVideosByUniqueId(string uniqueId)
        {
            ServiceResponse<List<VideoDTO>> response = new ServiceResponse<List<VideoDTO>>();
            try
            {
                var course = await _unitOfWork.AdminCourseRepository.GetFirst(x => x.CourseUniqueId == uniqueId);
                if (course != null)
                {
                    var list = await _unitOfWork.TrainingVideoRepository.GetAll(x => x.VideoCategoryId == course.CategoryId && x.Id == course.VideoId);
                    response.Message = "Record not found";
                    if (list.Count() > 0)
                    {
                        var categoryList = await _unitOfWork.VideoCategoryRepository.GetAll();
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
        public async Task<ServiceResponse<AdminCourseDTO>> GetAdminCourseByUniqueId(string uniqueId)
        {
            ServiceResponse<AdminCourseDTO> response = new ServiceResponse<AdminCourseDTO>();
            try
            {
                var course = await _unitOfWork.AdminCourseRepository.GetFirst(x => x.CourseUniqueId == uniqueId);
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
                var record = await _unitOfWork.TrainingRecordRepository.GetFirst(x => x.UserUniqueId == uniqueId);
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
        public async Task<ServiceResponse<List<TrainingRecord>>> GetAllUserTrainingRecordByUniqueId(string uniqueId)
        {
            ServiceResponse<List<TrainingRecord>> response = new ServiceResponse<List<TrainingRecord>>();
            try
            {
                var record = await _unitOfWork.TrainingRecordRepository.GetAll(x => x.CourseUniqueId == uniqueId);
                response.Message = "Record not found";
                if (record != null)
                {
                    response.Success = true;
                    response.Data = record.OrderByDescending(x => x.DateCreated).ToList();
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
                var quizList = await _unitOfWork.AdminCourseRepository.GetAll();
                var categories = await _unitOfWork.VideoCategoryRepository.GetAll();
                var videos = await _unitOfWork.TrainingVideoRepository.GetAll();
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
                                         VideoId = (int)q.VideoId,
                                         VideoTitle = v.VideoTitle,
                                         ExpiryDate = q.ExpiryDate,
                                         IsSchedule = q.IsSchedule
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
        #region Quiz Analytics
        [HttpGet("GetTrainingAnalyticsById")]
        public async Task<ServiceResponse<TrainingCampaignDetailsDTO>> GetTrainingAnalyticsById(string id)
        {
            ServiceResponse<TrainingCampaignDetailsDTO> response = new ServiceResponse<TrainingCampaignDetailsDTO>();
            try
            {
                var course = await _unitOfWork.AdminCourseRepository.GetFirst(x => x.CourseUniqueId == id);
                var users = await _unitOfWork.TrainingRecordRepository.GetAll(x => x.CourseUniqueId == id);
                var adminNotifications = await _unitOfWork.AdminNotificationRepository.GetAll(x => x.CampaignUniqueId == id);
                var notifyTypes = await _unitOfWork.NotifyTypeRepository.GetAll();
                response.Message = "Campagn Analytics not found.";
                if (course != null)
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
                    response.Data = new TrainingCampaignDetailsDTO()
                    {
                        StartDate = course.StartDate.ToString(),
                        EndDate = course.ExpiryDate.ToString(),
                        Enrolled = users.Count(),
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
        #region Create training campaign V2
        [HttpPost("CreateTrainingCampaignV2")]
        public async Task<ServiceResponse<string>> CreateTrainingCampaignV2(TrainingCampaignV2 data)
        {
            ServiceResponse<string> response = new();
            List<UserTrainingReport> userTrainingReports = new();
            response.Message = "Error! Something went wrong.";
            try
            {
                if (data is not null)
                {
                    if (data.Id == 0)
                    {
                        int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                        data.AdminId = userId;
                        data.Status = CampaignStatus.Active;
                        var result = await _unitOfWork.TrainingCampaignV2Repositiry.Add(data);
                        if (result is not null && result.Success)
                        {
                            // Get users from groups
                            List<int> groupsIds = new List<int>(Array.ConvertAll(data.CampaignGroups.Select(x => x.TrainingGroupId.ToString()).ToArray(), int.Parse));
                            var adminUsers = await _unitOfWork.AdminUserRepository.GetAll(x => x.AdminId == userId);
                            var users = groupsIds.Contains(0) ? adminUsers.ToList() : adminUsers.Where(obj => groupsIds.Contains(obj.GroupId)).ToList();
                            //Set Template
                            string templateString = data.TrainingFrequency == TrainingFrequency.SpecificDate ? Template.TrainingCampaignDefault : Template.TrainingTemplateNoEnd;
                            // Set end date on the base of Campaign Frequency
                            string endDate = StaticFunctions.GetEndDateByTrainingOverdays(DateTime.Parse(data.SpecificEndDate.ToString()), data.TrainingFrequency, data.OverDays, data.OverPeriod);
                            //set categories
                            List<string> campaignLinks = new();
                            data.CampaignCategories.ToList().ForEach(x =>
                            {
                                string page = x.IsAssignment ? "TakeAssignment" : "TakeTraining";
                                string link = $"{APIURL.BaseUrl}/{page}/ {result.Data.RowId.ToString()}/{{user_row_id}}";
                                campaignLinks.Add($"<a href=\"{link}\" style=\"text-decoration:none;\" >{x.CategoryName}</a>");
                            });
                            //Save users campaign details
                            users.ForEach(user =>
                                {
                                    templateString = templateString.Replace("{First_Name}", user.FirstName + " " + user.LastName);
                                    templateString = templateString.Replace("{TRAINING_CAMPAIGN_END_AT}", endDate);
                                    templateString = templateString.Replace("{assignment_list}", String.Join("<br>", campaignLinks));
                                    templateString = templateString.Replace("{user_row_id}", user.RowId.ToString());
                                    string campaignLink = String.Join("<br>", campaignLinks);
                                    UserTrainingReport report = new()
                                    {
                                        CampaignRowId = result.Data.RowId.ToString(),
                                        UserRowId = user.RowId.ToString(),
                                        AdminId = userId,
                                        FullName = user.FirstName + " " + user.LastName,
                                        Email = user.Email,
                                        TemplateString = templateString,
                                        CampaignLink = campaignLink.Replace("user_row_id}", user.RowId.ToString()),
                                        Contents =String.Join(",", data.CampaignCategories.Select(x=> x.CategoryName)),
                                        TrainingStatus = TrainingStatus.NotStarted
                                    };
                                    userTrainingReports.Add(report);
                                });
                            var resp = await _unitOfWork.UserTrainingReportRepositiry.AddMultiple(userTrainingReports);
                            //schedule campaign
                            _hangfireServices.ScheduleTrainingCampaign(result.Data.Id, data.StartDate);
                            //Schedule notifications
                            if (data.CampaignNotifications is not null)
                            {
                                var campaignNotify = data.CampaignNotifications;
                                var notifyType = await _unitOfWork.NotifyTypeRepository.GetById(campaignNotify.NotificationTypeId);
                                if (notifyType.Name.ToLower().Contains("welcome") || notifyType.Name.ToLower().Contains("after"))
                                {
                                    //string notifyTemplate = string.Empty;
                                    //long notifyTemplateId = campaignNotify.IsUser ? campaignNotify.UserNotifyTemplateId :
                                    //                        campaignNotify.IsManager ? campaignNotify.ManagerNotifyTemplateId :
                                    //                        campaignNotify.IsAdmin ? campaignNotify.AdminNotifyTemplateId : 0;
                                    //if (campaignNotify.IsUser)
                                    //{
                                    //    var templateobj = await _unitOfWork.EmailTemplateRepository.GetById(notifyTemplateId);
                                    //    notifyTemplate = templateobj.TemplateString;
                                    //    foreach (var user in userTrainingReports.ToList())
                                    //    {
                                    //        notifyTemplate = notifyTemplate.Replace("{assignment_list}", user.CampaignLink);
                                    //        EmailServices.SendEmail(_config, notifyTemplate, user.Email, "Welcome Training Campaigns");
                                    //    }
                                    //}

                                }
                                else if (notifyType.Name.ToLower().Contains("before") && data.TrainingFrequency != TrainingFrequency.NoEnd)
                                {
                                    _hangfireServices.ScheduleTrainingNotificiations(result.Data.Id, notifyType.Id, DateTime.Parse(endDate).AddDays(-1));
                                }
                                else if (notifyType.Name.ToLower().Contains("past"))
                                {
                                    _hangfireServices.ScheduleTrainingNotificiations(result.Data.Id, notifyType.Id, DateTime.Parse(endDate).AddDays(1));
                                }
                            }
                            response.Success = true;
                            response.Message = "Training campaign added successfully.";
                        }
                    }
                    else
                    {
                        var result = await _unitOfWork.TrainingCampaignV2Repositiry.Update(data);
                        if (result is not null && result.Success)
                        {
                            response.Success = true;
                            response.Message = "Training campaign updated successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Success = false;
            }
            return response;
        }
        #endregion
        #region Get All Training Campaigns V2
        [HttpGet("GetAllTrainingCampaignsV2")]
        public async Task<ServiceResponse<List<TrainingCampaignDTO>>> GetAllTrainingCampaignsV2()
        {
            ServiceResponse<List<TrainingCampaignDTO>> response = new();
            response.Data = new();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var campaigns = await _unitOfWork.TrainingCampaignV2Repositiry.GetAllWithNavigations(x => x.AdminId == userId);
                if (campaigns is not null)
                {
                    campaigns = campaigns.OrderByDescending(x => x.Id);
                    response.Data = campaigns.Select(x => new TrainingCampaignDTO
                    {
                        Id = x.Id,
                        RowId = x.RowId.ToString(),
                        Name = x.Name,
                        Groups = String.Join(",", x.CampaignGroups.Select(x => x.GroupName)),
                        Contents = String.Join(",", x.CampaignCategories.Select(x => x.CategoryName)),
                        Progress = 40,
                        Status = x.Status
                    }).ToList();
                    response.Success = true;
                    response.Message = "List of training campaigns";

                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Error! Something went wrong.";
                response.Success = false;
            }
            return response;
        }
        #endregion
        #region Get All User Reports By Id
        [HttpGet("GetAllUserTrainingReportsByRowId")]
        public async Task<ServiceResponse<List<UserTrainingReport>>> GetAllUserTrainingReportsByRowId(string Id)
        {
            ServiceResponse<List<UserTrainingReport>> response = new ServiceResponse<List<UserTrainingReport>>();
            try
            {
                var record = await _unitOfWork.UserTrainingReportRepositiry.GetAll(x => x.CampaignRowId == Id);
                response.Message = "Record not found";
                if (record != null)
                {
                    response.Success = true;
                    response.Data = record.ToList();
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
		#region Get Training Campaign Graph Data
		[HttpGet("GetTrainingCampaignAnalyticsById")]
		public async Task<ServiceResponse<TrainingCampaignDetailsDTO>> GetTrainingCampaignAnalyticsById(string Id)
		{
			ServiceResponse<TrainingCampaignDetailsDTO> response = new ServiceResponse<TrainingCampaignDetailsDTO>();
            response.Data.NotifyScheduleList = new();
            List<NotifyScheduleModel> notifyScheduleList = new();
			try
			{
				var campaign = await _unitOfWork.TrainingCampaignV2Repositiry.GetAllWithNavigations(x => x.RowId.ToString().Equals(Id));
                var quiz = campaign.FirstOrDefault();
                if (quiz != null)
                {
					var users = await _unitOfWork.UserTrainingReportRepositiry.GetAll(x => x.CampaignRowId == quiz.RowId.ToString());
					
					//var notifyTypes = await _unitOfWork.NotifyTypeRepository.GetAll();
					response.Message = "Campaign Analytics not found.";
					if (quiz != null)
					{
						var notifyTypes = await _unitOfWork.NotifyTypeRepository.GetById(quiz.CampaignNotifications.NotificationTypeId);
						notifyScheduleList.Add(new()
                        {
                            NotifyTypeName = notifyTypes.Name,
                            StartDate = quiz.StartDate.ToString("MM/dd/yyyy hh:mm tt"),
                            EndDate = quiz.SpecificEndDate?.ToString("MM/dd/yyyy hh:mm tt")
                        });
						//var notifyScheduleList = (from x in quiz.CampaignNotifications
						//						  join y in notifyTypes.ToList()
						//						  on x.NotifyTypeId equals y.Id
						//						  select new NotifyScheduleModel
						//						  {
						//							  NotifyTypeName = y.Name,
						//							  StartDate = x.DateCreated.ToString(),
						//							  EndDate = x.EndDate.ToString()
						//						  }).ToList();
						response.Data = new TrainingCampaignDetailsDTO()
						{
							StartDate = quiz.StartDate.ToString(),
							EndDate = quiz.SpecificEndDate?.ToString(),
							Enrolled = users.ToList().Count,
                            Status = quiz.Status,
							NotifyScheduleList = notifyScheduleList
						};                        
						response.Success = true;
						response.Message = "Campaign Analytics Data.";
					}
				}
			}
			catch (Exception ex)
			{
				response.Exception = ex.Message;
			}

			return response;
		}
		#endregion
		#region Get Campaign User Completion Analytics
		[HttpGet("GetTrainingCampaignGraphDataById")]
		public async Task<ServiceResponse<RiskHistoryDTO>> GetTrainingCampaignGraphDataById(string Id)
		{
			ServiceResponse<RiskHistoryDTO> response = new();
			response.Data = new();
			try
			{
				var campaign = await _unitOfWork.TrainingCampaignV2Repositiry.GetByRowId(Guid.Parse(Id));

				var userReports = await _unitOfWork.UserTrainingReportRepositiry.GetAll(x => x.CampaignRowId == campaign.RowId.ToString());
				if (userReports is not null && userReports.Any())
				{
					response.Data.Data.Add(0);
					response.Data.Dates.Add(string.Empty);
                    var usersStats = userReports.Where(x => x.IsWatched || x.IsWatched).GroupBy(x => x.DateUpdated.HasValue ? x.DateUpdated.Value.Date : (DateTime?)null);
					foreach (var item in usersStats)
					{
						response.Data.Data.Add(item.Count());
						response.Data.Dates.Add(item.Key?.ToString("dd/MMM"));
					}
					response.Success = true;
					response.Message = "Single campaign graph data.";
				}
			}
			catch (Exception ex)
			{
				response.Success = false;
				response.Exception = ex.Message;
				response.Message = "Error! Something went wrong.";
			}
			return response;
		}
        #endregion
        #region Get Training Campaign V2 By Id
        [HttpGet("GetTrainingCampaignV2ById")]
        public async Task<ServiceResponse<TrainingCampaignV2>> GetTrainingCampaignV2ById(string Id)
        {
            ServiceResponse<TrainingCampaignV2> response = new();
            response.Data = new();
            try
            {

                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var campaign = await _unitOfWork.TrainingCampaignV2Repositiry.GetByRowId(Guid.Parse(Id));
                if (campaign is not null)
                {
                    response.Data = campaign;
                    response.Success = true;
                    response.Message = "Training campaign data.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Exception = ex.Message;
                response.Message = "Error! Something went wrong.";
            }
            return response;
        }
        #endregion
        #region Update Training Campaign V2
        [HttpPost("UpdateTrainingCampaignV2")]
        public async Task<ServiceResponse<string>> UpdateTrainingCampaignV2(TrainingCampaignV2 data)
        {
            ServiceResponse<string> response = new();
            TrainingCampaignV2 campaign = new();
            try
            {
                if (data is not null)
                {
                    var result = await _unitOfWork.TrainingCampaignV2Repositiry.GetById(data.Id);
                    if (result is not null)
                    {
                        result.Name = data.Name;
                        var updatedResponse = await _unitOfWork.TrainingCampaignV2Repositiry.Update(result);
                        if (updatedResponse is not null && updatedResponse.Success)
                        {
                            response.Success = true;
                            response.Message = "Campaign updated successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Something went wrong while updating data.";
            }
            return response;
        }
        #endregion
        #region Clone Training Campaign V2
        [HttpPost("CloneTrainingCampaignV2")]
        public async Task<ServiceResponse<string>> CloneTrainingCampaignV2(TrainingCampaignV2 data)
        {
            ServiceResponse<string> response = new();
            try
            {
                if (data != null)
                {
                    // Create a new instance of TrainingCampaignV2 and copy properties
                    var newCampaign = new TrainingCampaignV2
                    {
                        Name = data.Name,
                        AdminId = data.AdminId,
                        Status = CampaignStatus.Active,
                        StartDate = data.StartDate,
                        SpecificEndDate = data.SpecificEndDate,
                        TrainingFrequency = data.TrainingFrequency,
                        OverDays = data.OverDays,
                        OverPeriod = data.OverPeriod,
                    };

                    var result = await _unitOfWork.TrainingCampaignV2Repositiry.Add(newCampaign);
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Campaign cloned successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Success = false;
                response.Message = "Something went wrong while cloning campaign.";
            }
            return response;
        }

        #endregion

    }
}
