using BHW.Common.AdminModels;
using BHW.Common.DTO;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.EmployeeDTO;
using BHW.Common.DTO.EmployeeQuizDTO;
using BHW.Common.DTO.PostMarkDTO;
using BHW.Common.EncryptDecrypt;
using BHW.Common.Enum;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Data.Migrations;
using BHW.QueryResource.Common;
using BHW.Server.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
using Template = BHW.QueryResource.Common.Templates;

namespace BHW.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdminQuizController : ControllerBase
    {
        private readonly ILogger<QuizController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly string rootDirectory;
        private static string templateString = string.Empty;
        private static string logo = string.Empty;
        public AdminQuizController(IUnitOfWork unitOfWork, ILogger<QuizController> logger, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _config = config;
            rootDirectory = @"C:\Learn2DefendData\";
        }
        #region Admin Create Quiz

        [HttpPost("SaveQuiz")]
        public async Task<ActionResult<ServiceResponse<List<DeliveryStatus>>>> SaveCreateQuiz([FromBody] CreateQuizDTO data)
        {
            ServiceResponse<List<DeliveryStatus>> response = new ServiceResponse<List<DeliveryStatus>>();
            List<string> userEmails = new();
            List<UserEmailDTO> userEmailList = new();
            List<DeliveryStatus> deliveryStatuses = new();
            List<QuizRecord> employeesList = new();
            List<UserActiveCampaign> activeCampaignList = new();
            int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            Guid guid = Guid.NewGuid();
            string quizLink = string.Empty;
            try
            {
                if (data != null)
                {
                    CreateQuiz obj = new CreateQuiz()
                    {
                        QuizUniqueId = guid.ToString(),
                        AdminUserID = userId,
                        CategoryId = data.CategoryId,
                        ExpiryDate = data.ExpiryDate,
                        NumberOfQuestions = data.NumberOfQuestions,
                        ReleaseGrade = data.ReleaseGrade,
                        ShuffleQuestions = data.ShuffleQuestions,
                        SubmitMessage = data.SubmitMessage,
                        RequiredQuestions = data.RequiredQuestions,
                        PassingPercentage = data.PassingPercentage,
                        AllowSubmission = data.AllowSubmission,
                        IsSchedule = data.IsSchedule
                    };
                    //Create Quiz link
                    quizLink = APIURL.BaseUrl + "TakeQuiz/" + guid.ToString() + "/";
                    string link = quizLink;
                    //Save Create Quiz in Database
                    //var result = await _unitOfWork.AdminRepositrory.SaveCreateQuiz(obj);
                    var result = await _unitOfWork.CreateQuizRepository.Add(obj);
                    var quizCategory =await _unitOfWork.QuizCategoryRepository.GetById(data.CategoryId);
                    //Setup Background job
                    if (data.IsSchedule)
                    {
                        BHW.Data.Infrastructure.Entities.BackgroundJob job = new()
                        {
                            UserId = userId,
                            ModuleType = Convert.ToInt32(ModuleType.QuizModule),
                            CampaignUniqueId = obj.QuizUniqueId,
                            StartDate = Convert.ToDateTime(data.StartDate),
                            IsSend = false
                        };
                        var background = await _unitOfWork.BackgroundJobRepository.Add(job);
                        response.Message = "Quiz link has been schedule.";
                        response.Success = true;
                    }
                    // Schedule Admin Notification
                    if (data.AdminNotifyId != 0)
                    {
                        var adminNotifyList = await _unitOfWork.AdminNotificationRepository.GetAll(x => x.UniqueId == data.AdminNotifyId);
                        foreach (var item in adminNotifyList.ToList())
                        {
                            logo = item.LogoUrl;
                            templateString = item.NotifyTemplateString;
                            item.AdminId = userId;
                            item.EndDate = (DateTime)data.ExpiryDate;
                            item.CampaignName = "Quiz Campaign";
                            item.CampaignType = (int)ModuleType.QuizModule;
                            item.CampaignUniqueId = obj.QuizUniqueId;
                            var adminResult =await _unitOfWork.AdminNotificationRepository.Update(item);
                        }
                    }
                    //send Emails To Employees
                    if (result.Success && data.Emails.Any())
                    {
                        string emails = data.Emails.Replace(";", "!").Replace(" ", "!").Replace("\n", "!");
                        var emailsList = emails.Split('!');
                        foreach (var email in emailsList)
                        {
                            if (!string.IsNullOrEmpty(email))
                            {
                                userEmails.Add(email);
                            }
                        }
                    }
                    else if (result.Success && data.CSVFILE.Any())
                    {
                        var fileLines = data.CSVFILE.Split(',');
                        foreach (var email in fileLines)
                        {
                            bool isEmail = Regex.IsMatch(email, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                            if (isEmail)
                            {
                                userEmails.Add(email);
                            }
                        }
                    }
                    else if (data.AllUsers)
                    {
                        var users =await _unitOfWork.AdminUserRepository.GetAll();
                        var userList = users.ToList();
                        if (userList != null && userList.Count > 0)
                        {
                            userList.ForEach(x => userEmails.Add(x.Email));
                        }
                    }
                    else if (data.Groups != null && data.Groups.Count > 0)
                    {
                        foreach (var item in data.Groups)
                        {
                            var users =await _unitOfWork.AdminUserRepository.GetAll(x => x.GroupId == item);
                            var userList = users.ToList();
                            if (userList != null && userList.Count > 0)
                            {
                                userList.ForEach(x => userEmails.Add(x.Email));
                            }
                        }
                    }
                    else if (string.IsNullOrWhiteSpace(data.CSVFILE) && string.IsNullOrWhiteSpace(data.Emails))
                    {
                        link = "Here is the quiz link copy and share to respective members \n" + quizLink;
                        EmailServices.SendEmailByPostmark(_config, link, "anwarlord@hotmail.com", "Quiz Link");
                        response.Exception = quizLink;
                        response.Message = "QuizLink";
                        response.Success = true;
                    }
                    if (userEmails != null && userEmails.Count > 0)
                    {
                        foreach (var email in userEmails)
                        {
                            string linkUrl = string.Empty;
                            Guid uid = Guid.NewGuid();
                            linkUrl = link + uid.ToString();
                            string templateEmail = string.Empty;
                            templateEmail = !string.IsNullOrEmpty(templateString) ? Template.SampleTemplate.Replace("{Body}", templateString) : Template.DefaultTemplate;
                            var user =await _unitOfWork.AdminUserRepository.GetFirst(x => x.Email == email);
                            templateEmail = user != null ? templateEmail.Replace("{First_Name}", user.FirstName) : templateEmail.Replace("{First_Name}", " ");
                            templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN}", quizCategory.Title);
                            templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN_END_AT}", data.ExpiryDate.ToString());
                            templateEmail = templateEmail.Replace("{LOGIN_LINK}", Template.LinkAnchorTag);
                            templateEmail = templateEmail.Replace("{LINK}", linkUrl);
                            templateEmail = templateEmail.Replace("{Logo}", logo);
                            //Add new User
                            int Id = default;
                            var userData = await _unitOfWork.AdminUserRepository.GetFirst(x => x.Email == email);
                            if (userData != null && !string.IsNullOrEmpty(userData.Email))
                            {
                                Id = (int)userData.Id;
                            }
                            else
                            {
                                AdminUser adminUser = new()
                                {
                                    Email = email,
                                };
                                var responseData =await _unitOfWork.AdminUserRepository.Add(adminUser);
                                Id =(int) responseData.Data.Id;
                            }

                           
                            UserActiveCampaign activeCampaign = new()
                            {
                                UserEmail = email,
                                CampaignType = (int)ModuleType.QuizModule,
                                AssignmentName = quizCategory.Title,
                            };
                            activeCampaignList.Add(activeCampaign);
                                templateEmail = string.Empty;
                                templateEmail = Template.DefaultTemplate;
                                templateEmail = user != null ? templateEmail.Replace("{First_Name}", user.FirstName) : templateEmail.Replace("{First_Name}", " ");
                                templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN}", quizCategory.Title);
                                templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN_END_AT}", data.ExpiryDate.ToString());
                                templateEmail = templateEmail.Replace("{LOGIN_LINK}", Template.LinkAnchorTag);
                                templateEmail = templateEmail.Replace("{LINK}", linkUrl);
                                templateEmail = templateEmail.Replace("{Logo}", logo);
                                templateEmail = templateEmail.Replace("{assignment_list}", "Quiz Campaign");
                                UserEmailDTO emailDTO = new() { Email = email, TemplateString = templateEmail };
                                userEmailList.Add(emailDTO);
                                QuizRecord employee = new QuizRecord()
                                {
                                    EmployeeEmail = email,
                                    EmployeeId = Id,
                                    UserUniqueId = uid.ToString(),
                                    QuizUniqueId = obj.QuizUniqueId,
                                    Link = linkUrl,
                                    EmailTemplate = templateEmail
                                };
                                employeesList.Add(employee);
                                
                                response.Message = "Quiz link has been sent.";
                                response.Success = true;
                        }
                        var activeResult = await _unitOfWork.UserActiveCampaignRepository.AddMultiple(activeCampaignList);
                        if (userEmailList.Any() && !data.IsSchedule)
                        {
                            var emailResponse = await EmailServices.SendBulkEmailsByPostmark(_config, userEmailList, "Phishing Link");

                            for (int i = 0; i < emailResponse.Count; i++)
                            {
                                DeliveryStatus deliveryStatus = new()
                                {
                                    Subject = "Phishing Link",
                                    MessageId = emailResponse[i].MessageID,
                                    SentAt = DateTime.UtcNow.ToString(),
                                    Status = emailResponse[i].Message,
                                    CampaignId = obj.QuizUniqueId,
                                    Email = userEmailList[i].Email
                                };
                                if (!string.IsNullOrEmpty(emailResponse[i].To))
                                {
                                    employeesList.FirstOrDefault(x => x.EmployeeEmail == userEmailList[i].Email).IsDeliverd = true;
                                    employeesList.FirstOrDefault(x => x.EmployeeEmail == userEmailList[i].Email).MessageId = emailResponse[i].MessageID;
                                }
                                deliveryStatuses.Add(deliveryStatus);
                            }
                            var emp = await _unitOfWork.QuizRecordRepository.AddMultiple(employeesList);
                            var delivery = await _unitOfWork.EmailDeliveryStatusRepository.AddMultiple(deliveryStatuses);
                            if (delivery.Success)
                            {
                                response.Data = deliveryStatuses;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Success = false;
                response.Message = "Error! Something went wrong.";
            }

            return response;
        }
        [HttpGet("GetAdminQuizById")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<CreateQuiz>>> GetAdminQuizById(string id)
        {
            ServiceResponse<CreateQuiz> response = new ServiceResponse<CreateQuiz>();
            try
            {
                response.Data =await _unitOfWork.CreateQuizRepository.GetFirst(x => x.QuizUniqueId == id);
                response.Message = "Sorry create quiz object not found.";
                if (response.Success && response.Data != null)
                {
                    response.Message = "Create quiz object.";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Success = false;
            }
            return response;
        }
        [HttpPost("SaveEmployeeQuiz")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<string>>> SaveEmployeeQuiz(QuizRecordDTO recordDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (recordDTO != null)
                {
                    var quiz = await _unitOfWork.QuizRecordRepository.GetFirst(x => x.UserUniqueId == recordDTO.UserUniqueId);
                    if (quiz != null)
                    {
                        quiz.QuizSubmitDate = DateTime.Now;
                        quiz.ObtainScore = recordDTO.ObtainScore;
                        quiz.IsSubmitted = recordDTO.IsSubmitted;
                        quiz.TotalScore = recordDTO.TotalScore;
                        quiz.QuizUniqueId = recordDTO.QuizUniqueId;
                        quiz.Remarks = recordDTO.Remarks;
                        quiz.FullName = recordDTO.FullName;
                        var result = await _unitOfWork.QuizRecordRepository.Update(quiz);
                        if (result.Data != null)
                        {
                            response.Success = true;
                            response.Message = "Quiz submitted";
                        }
                    }
                    else
                    {
                        QuizRecord quizRecord = new QuizRecord()
                        {
                            EmployeeEmail = recordDTO.EmployeeEmail,
                            QuizSubmitDate = DateTime.Now,
                            ObtainScore = recordDTO.ObtainScore,
                            IsSubmitted = recordDTO.IsSubmitted,
                            TotalScore = recordDTO.TotalScore,
                            QuizUniqueId = recordDTO.QuizUniqueId,
                            Remarks = recordDTO.Remarks,
                            FullName = recordDTO.FullName
                    };
                        var result = await _unitOfWork.QuizRecordRepository.Add(quizRecord);
                        if (result.Data != null)
                        {
                            response.Success = true;
                            response.Message = "Quiz submitted";
                        }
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
        [HttpGet("GetEmployeeRecordById")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<QuizRecordDTO>>> GetEmployeeRecordById(string encodedId)
        {
            ServiceResponse<QuizRecordDTO> response = new ServiceResponse<QuizRecordDTO>();
            try
            {
                var quizRecord =await _unitOfWork.QuizRecordRepository.GetFirst(x => x.UserUniqueId == encodedId);
                if (quizRecord != null)
                {
                    response.Data = new QuizRecordDTO()
                    {
                        EmployeeEmail = quizRecord.EmployeeEmail,
                        FullName = quizRecord.FullName,
                        IsSubmitted = quizRecord.IsSubmitted,
                        IsDeliverd = quizRecord.IsDeliverd,
                        IsClick = quizRecord.IsClick
                    };
                    quizRecord.IsClick = true;
                    var result = await _unitOfWork.QuizRecordRepository.Update(quizRecord);
                    response.Success = true;
                    response.Message = "Employee record";
                }
                else
                {
                    response.Success = false;
                    response.Message = "Employee does not exists";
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
        [HttpGet("GetEmployeeRecordByEmail")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<QuizRecordDTO>>> GetEmployeeRecordByEmail(string email)
        {
            ServiceResponse<QuizRecordDTO> response = new ServiceResponse<QuizRecordDTO>();
            try
            {
                var quizRecord = await _unitOfWork.QuizRecordRepository.GetFirst(x => x.EmployeeEmail == email);
                if (quizRecord != null)
                {
                    response.Data = new QuizRecordDTO()
                    {
                        EmployeeEmail = quizRecord.EmployeeEmail,
                        IsSubmitted = quizRecord.IsSubmitted,
                        IsDeliverd = quizRecord.IsDeliverd,
                        IsClick = quizRecord.IsClick
                    };
                    response.Success = true;
                    response.Message = "Employee record";
                }
                else
                {
                    response.Success = false;
                    response.Message = "Employee does not exists";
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
        [HttpGet("GetAlladminQuizList")]
        public async Task<ActionResult<ServiceResponse<List<CreateQuizDTO>>>> GetAllAdminQuizList()
        {
            ServiceResponse<List<CreateQuizDTO>> response = new ServiceResponse<List<CreateQuizDTO>>();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var quizes =await _unitOfWork.CreateQuizRepository.GetAll();
                var quizList = quizes.OrderByDescending(x => x.DateCreated).ToList();
                var categories =await _unitOfWork.QuizCategoryRepository.GetAll();
                var createQuizList = quizList.Where(x => x.AdminUserID == userId).ToList();
                response.Message = "Record not found";
                if (createQuizList.Count() > 0)
                {
                    response.Data = (from q in createQuizList
                                     join c in categories
                                     on q.CategoryId equals c.Id
                                     select new CreateQuizDTO
                                     {
                                         QuizUniqueId = q.QuizUniqueId,
                                         CategoryName = c.Title,
                                         ExpiryDate = q.ExpiryDate,
                                         NumberOfQuestions = q.NumberOfQuestions,
                                         ReleaseGrade = q.ReleaseGrade,
                                         ShuffleQuestions = q.ShuffleQuestions,
                                         SubmitMessage = q.SubmitMessage,
                                         RequiredQuestions = q.RequiredQuestions,
                                         PassingPercentage = q.PassingPercentage,
                                         IsSchedule = q.IsSchedule
                                     }).ToList();
                    response.Success = true;
                    response.Message = "Admin created quiz list";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Error! something went wrong";
            }
            return response;
        }
        [HttpGet("GetAllEmployeesListByUniqueId")]
        public async Task<ActionResult<ServiceResponse<List<QuizRecord>>>> GetAllEmployeesListByUniqueId(string quizUniqueId)
        {
            ServiceResponse<List<QuizRecord>> response = new ServiceResponse<List<QuizRecord>>();
            try
            {
                var quizList =await _unitOfWork.QuizRecordRepository.GetAll();
                var createQuizList = quizList.Where(x => x.QuizUniqueId == quizUniqueId).OrderByDescending(x => x.DateCreated).ToList();
                response.Message = "Record not found";
                if (createQuizList.Count() > 0)
                {
                    response.Data = createQuizList;
                    response.Success = true;
                    response.Message = "Employee quiz record list";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Error! something went wrong";
            }
            return response;
        }
        [HttpPost("SendEmployeeReportEmail")]
        public async Task<ActionResult<ServiceResponse<string>>> SendEmployeeReportEmail(SendEmailDTO req) 
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                var empReportList = await _unitOfWork.QuizRecordRepository.GetAll();
                var report = empReportList.FirstOrDefault(x => x.EmployeeEmail == req.Email && x.QuizUniqueId == req.QuizUniqueId);
                var createQuiz =await _unitOfWork.CreateQuizRepository.GetFirst(x => x.QuizUniqueId == req.QuizUniqueId);
                var quizCategory = await _unitOfWork.QuizRepository.GetFirst(x => x.CategoryId == createQuiz.CategoryId);
                if (report != null)
                {
                    string link = APIURL.BaseUrl + "correctanswers/" + report.QuizUniqueId;
                    //string textFile =Path.Combine( rootDirectory ,"ReportTemplate.txt");
                    //string template = System.IO.File.ReadAllText(textFile);
                    string template = Template.ReportTemplate;
                    template = template.Replace("{FirstName}", report.FullName);
                    template = template.Replace("{Remarks}", report.Remarks.ToLower());
                    template = template.Replace("{Link}", link);
                    template = template.Replace("{QuizName}", quizCategory.Title);
                    template = template.Replace("{Obtained}", report.ObtainScore.ToString());
                    template = template.Replace("{Total}", report.TotalScore.ToString());
                    EmailServices.SendEmail(_config, template, req.Email, "Quiz Report");
                    response.Success = true;
                    response.Message = "The quiz report has been sent to this email " + req.Email;
                    response.Data = "Email Sent";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error! something went wrong on sending email." + ex.Message;
                response.Data = ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteAdminQuizById")]
        public async Task<ServiceResponse<string>> DeleteAdminQuizById(string id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                var adminQuiz =await _unitOfWork.CreateQuizRepository.GetFirst(x => x.QuizUniqueId == id);
                var result =await _unitOfWork.CreateQuizRepository.Delete(adminQuiz.Id);

                if (result != null)
                {
                    response.Success = true;
                    response.Message = "Wizard has been deleted successfully.";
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

        #region Admin Training Course
        [HttpPost("SaveAdminCourse")]
        public async Task<ServiceResponse<List<DeliveryStatus>>> SaveAdminCourse(AdminCourseDTO data)
        {
            ServiceResponse<List<DeliveryStatus>> response = new ServiceResponse<List<DeliveryStatus>>();
            List<string> userEmails = new();
            List<UserEmailDTO> userEmailList = new();
            List<DeliveryStatus> deliveryStatuses = new();
            List<TrainingRecord> trainingRecordList = new(); 
            List<UserActiveCampaign> activeCampaignList = new(); 
            string templateString = string.Empty;
            string logo = string.Empty;
            int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            Guid guid = Guid.NewGuid();
            string quizLink = string.Empty;
            try
            {
                if (data != null)
                {
                    AdminCourse obj = new AdminCourse()
                    {
                        CourseUniqueId = guid.ToString(),
                        AdminUserID = userId,
                        CategoryId = data.CategoryId,
                        ExpiryDate = data.ExpiryDate,
                        VideoId = data.VideoId,
                        AllowSubmission = data.AllowSubmission,
                        IsSchedule = data.IsSchedule
                    };
                    //Create Quiz link
                    quizLink = APIURL.BaseUrl + "TakeTraining/" + guid.ToString() + "/";
                    string link = quizLink;
                    //Save admin setup course in Database
                    var result = await _unitOfWork.AdminCourseRepository.Add(obj);
                    var trainingCategory = await _unitOfWork.VideoCategoryRepository.GetById(data.CategoryId);
                    // Setup BackGround Job
                    if (data.IsSchedule)
                    {
                        BHW.Data.Infrastructure.Entities.BackgroundJob job = new()
                        {
                            UserId = userId,
                            ModuleType = Convert.ToInt32(ModuleType.TrainingModule),
                            CampaignUniqueId = obj.CourseUniqueId,
                            StartDate = Convert.ToDateTime(data.StartDate),
                            IsSend = false
                        };
                        var background =await _unitOfWork.BackgroundJobRepository.Add(job);
                        response.Message = "Training campaign has been schedule.";
                        response.Success = true;
                    }
                    // Schedule Admin Notification
                    if (data.AdminNotifyId != 0)
                    {
                        var adminNotifyList =await _unitOfWork.AdminNotificationRepository.GetAll(x=> x.UniqueId ==data.AdminNotifyId);
                        foreach (var item in adminNotifyList.ToList())
                        {
                            logo = item.LogoUrl;
                            templateString = item.NotifyTemplateString;
                            item.AdminId = userId;
                            item.EndDate = (DateTime)data.ExpiryDate;
                            item.CampaignName = "Training Campaign";
                            item.CampaignType = (int)ModuleType.TrainingModule;
                            item.CampaignUniqueId = obj.CourseUniqueId;
                            var adminResult = await _unitOfWork.AdminNotificationRepository.Update(item);
                        }
                    }
                    //send Emails To Employees
                    if (result.Success && data.Emails.Any())
                    {
                        string emails = data.Emails.Replace(";", "!").Replace(" ", "!").Replace("\n", "!");
                        var emailsList = emails.Split('!');
                        foreach (var email in emailsList)
                        {
                            if (!string.IsNullOrEmpty(email))
                            {
                                userEmails.Add(email);
                            }
                        }
                    }
                    else if (result.Success && data.CSVFILE.Any())
                    {
                        var fileLines = data.CSVFILE.Split(',');
                        foreach (var email in fileLines)
                        {
                            bool isEmail = Regex.IsMatch(email, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                            if (isEmail)
                            {
                                userEmails.Add(email);
                            }
                        }
                    }
                    else if (data.AllUsers)
                    {
                        var users =await _unitOfWork.AdminUserRepository.GetAll();
                        var userList = users.ToList();
                        if (userList != null && userList.Count > 0)
                        {
                            userList.ForEach(x => userEmails.Add(x.Email));
                        }
                    }
                    else if (data.Groups != null && data.Groups.Count > 0)
                    {
                        foreach (var item in data.Groups)
                        {
                            var users =await _unitOfWork.AdminUserRepository.GetAll(x => x.GroupId == item);
                            var userList = users.ToList();
                            if (userList != null && userList.Count > 0)
                            {
                                userList.ForEach(x => userEmails.Add(x.Email));
                            }
                        }
                    }
                    else if (string.IsNullOrWhiteSpace(data.CSVFILE) && string.IsNullOrWhiteSpace(data.Emails))
                    {
                        link = "Here is the training link copy and share to respective members \n" + quizLink;
                        EmailServices.SendEmail(_config, link, "anwarlord@hotmail.com", "Quiz Link");
                        response.Exception = quizLink;
                        response.Message = "QuizLink";
                        response.Success = true;
                    }

                    if (userEmails != null && userEmails.Count > 0)
                    {
                        foreach (var email in userEmails)
                        {
                            string linkUrl = string.Empty;
                            Guid uid = Guid.NewGuid();
                            linkUrl = link + uid.ToString();
                            string templateEmail = string.Empty;
                            templateEmail = !string.IsNullOrEmpty(templateString) ? Template.SampleTemplate.Replace("{Body}", templateString) : Template.DefaultTemplate;
                            var user =await _unitOfWork.AdminUserRepository.GetFirst(x => x.Email == email);
                            templateEmail = user != null ? templateEmail.Replace("{First_Name}", user.FirstName) : templateEmail.Replace("{First_Name}", " ");
                            templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN}", trainingCategory.Title);
                            templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN_END_AT}", data.ExpiryDate.ToString());
                            templateEmail = templateEmail.Replace("{LOGIN_LINK}", Template.LinkAnchorTag);
                            templateEmail = templateEmail.Replace("{LINK}", linkUrl);
                            templateEmail = templateEmail.Replace("{Logo}", logo);

                            //Add new User
                            int Id = default;
                            var userData =await _unitOfWork.AdminUserRepository.GetFirst(x => x.Email == email);
                            if (userData != null && !string.IsNullOrEmpty(userData.Email))
                            {
                                Id = (int)userData.Id;
                            }
                            else
                            {
                                AdminUser adminUser = new()
                                {
                                    Email = email,
                                };
                                var responseData = await _unitOfWork.AdminUserRepository.Add(adminUser);
                                Id = (int)responseData.Data.Id;
                            }
                            TrainingRecord employee = new TrainingRecord()
                            {
                                EmployeeId = Id,
                                EmployeeEmail = email,
                                UserUniqueId = uid.ToString(),
                                CourseUniqueId = obj.CourseUniqueId,
                                Link = linkUrl,
                                EmailTemplate = templateEmail
                            };
                            trainingRecordList.Add(employee);
                            UserActiveCampaign activeCampaign = new()
                            {
                                UserEmail = email,
                                CampaignType = (int)ModuleType.TrainingModule,
                                AssignmentName = trainingCategory.Title,
                            };
                            activeCampaignList.Add(activeCampaign);
                                templateEmail = string.Empty;
                                templateEmail = Template.DefaultTemplate;
                                templateEmail = user != null ? templateEmail.Replace("{First_Name}", user.FirstName) : templateEmail.Replace("{First_Name}", " ");
                                templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN}", trainingCategory.Title);
                                templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN_END_AT}", data.ExpiryDate.ToString());
                                templateEmail = templateEmail.Replace("{LOGIN_LINK}", Template.LinkAnchorTag);
                                templateEmail = templateEmail.Replace("{LINK}", linkUrl);
                                templateEmail = templateEmail.Replace("{Logo}", logo);
                                templateEmail = templateEmail.Replace("{assignment_list}", "Training Campaign");
                                UserEmailDTO emailDTO = new() { Email = email, TemplateString = templateEmail };
                                userEmailList.Add(emailDTO);
                                response.Message = "Training link has been sent.";
                                response.Success = true;
                        }
                        var activeResult = await _unitOfWork.UserActiveCampaignRepository.AddMultiple(activeCampaignList);
                        if (userEmailList.Any() && !data.IsSchedule)
                        {
                            var emailResponse = await EmailServices.SendBulkEmailsByPostmark(_config, userEmailList, "Phishing Link");

                            for (int i = 0; i < emailResponse.Count; i++)
                            {
                                DeliveryStatus deliveryStatus = new()
                                {
                                    Subject = "Phishing Link",
                                    MessageId = emailResponse[i].MessageID,
                                    SentAt = DateTime.UtcNow.ToString(),
                                    Status = emailResponse[i].Message,
                                    CampaignId = obj.CourseUniqueId,
                                    Email = userEmailList[i].Email
                                };
                                if (string.IsNullOrEmpty(emailResponse[i].To))
                                {
                                    trainingRecordList.FirstOrDefault(x => x.EmployeeEmail == userEmailList[i].Email).IsDeliverd = false;
                                    trainingRecordList.FirstOrDefault(x => x.EmployeeEmail == userEmailList[i].Email).MessageId = emailResponse[i].MessageID;
                                }
                                deliveryStatuses.Add(deliveryStatus);
                            }
                            var emp = await _unitOfWork.TrainingRecordRepository.AddMultiple(trainingRecordList);
                            var delivery = await _unitOfWork.EmailDeliveryStatusRepository.AddMultiple(deliveryStatuses);
                            if (delivery.Success)
                            {
                                response.Data = deliveryStatuses;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Success = false;
                response.Message = "Error! Something went wrong.";
            }
            return response;
        }
        #endregion

        #region Admin Schedule Job
        [HttpGet("GetAllAdminScheduleJobs")]
        public async Task<ActionResult<ServiceResponse<List<AdminScheduleJob>>>> GetAllAdminScheduleJobs()
        {
            ServiceResponse<List<AdminScheduleJob>> response = new ServiceResponse<List<AdminScheduleJob>>();
            response.Data = new();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var jobs =await _unitOfWork.BackgroundJobRepository.GetAll(x => x.UserId == userId && x.IsDeleted == false);
               var jobList = jobs.OrderByDescending(x => x.DateCreated).ToList();
                response.Message = "Record not found";
                if (jobList.ToList().Count > 0)
                {

                    var quizCampaigns = await _unitOfWork.CreateQuizRepository.GetAll();
                    var quizCategories = await _unitOfWork.QuizCategoryRepository.GetAll();
                    var trainingCampaigns =await _unitOfWork.AdminCourseRepository.GetAll();
                    var trainingCategories = await _unitOfWork.VideoCategoryRepository.GetAll();
                    var phishingCampaigns = await _unitOfWork.AdminPhishingRepository.GetAll();
                    var phishingCategories = await _unitOfWork.PhishingCategoryRepository.GetAll();


                    foreach (var job in jobList)
                    {
                        //AdminScheduleJob scheduleJob = new();
                        //switch (job.ModuleType)
                        //{
                        //    case ModuleType.QuizModule:
                        //        var quizes = _unitOfWork.CreateQuizRepository.GetAll(x => x.QuizUniqueId == job.CampaignUniqueId && x.AdminUserID == job.UserId);
                        //    default:
                        //}
                        AdminScheduleJob scheduleJob = job.ModuleType switch
                        {
                            (int)ModuleType.QuizModule => (from campaign in quizCampaigns.Where(x => x.QuizUniqueId == job.CampaignUniqueId && x.AdminUserID == job.UserId)
                                                               join category in quizCategories
                                                               on campaign.CategoryId equals category.Id
                                                               select new AdminScheduleJob
                                                               {
                                                                   ScheduleJobId = (int)job.Id,
                                                                   ModuleName = "Quiz",
                                                                   CampaignName = category.Title?? string.Empty,
                                                                   StartDate = job.StartDate.ToString() ?? string.Empty,
                                                                   ExpiryDate = campaign.ExpiryDate.ToString() ?? string.Empty,
                                                                   IsSend = job.IsSend
                                                               }).FirstOrDefault(),

                            (int)ModuleType.TrainingModule => (from campaign in trainingCampaigns.Where(x => x.CourseUniqueId == job.CampaignUniqueId && x.AdminUserID == job.UserId)
                                                               join category in trainingCategories
                                                               on campaign.CategoryId equals category.Id
                                                               select new AdminScheduleJob
                                                               {
                                                                   ScheduleJobId = (int)job.Id,
                                                                   ModuleName = "Training",
                                                                   CampaignName = category.Title?? string.Empty,
                                                                   StartDate = job.StartDate.ToString() ?? string.Empty,
                                                                   ExpiryDate = campaign.ExpiryDate.ToString() ?? string.Empty,
                                                                   IsSend = job.IsSend
                                                               }).FirstOrDefault(),

                            (int)ModuleType.PhishingModule => (from campaign in phishingCampaigns.Where(x => x.PhishingUniqueId == job.CampaignUniqueId && x.AdminUserID == job.UserId)
                                                               join category in phishingCategories
                                                               on campaign.CategoryId equals category.Id
                                                               select new AdminScheduleJob
                                                               {
                                                                   ScheduleJobId = (int)job.Id,
                                                                   ModuleName = "Phishing",
                                                                   CampaignName = category.Title ?? string.Empty,
                                                                   StartDate =job.StartDate.ToString()?? string.Empty,
                                                                   ExpiryDate =campaign.ExpiryDate.ToString()?? string.Empty,
                                                                   IsSend = job.IsSend
                                                               }).FirstOrDefault(), 
                        };
                        response.Data.Add(scheduleJob);
                    }
                    response.Success = true;
                    response.Message = "Admin Created Schedule Jobs";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Error! something went wrong";
            }
            return response;
        }

        [HttpDelete("DeleteAdminScheduleJobById")]
        public async Task<ServiceResponse<string>> DeleteAdminScheduleJobById(int id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                var adminQuiz =await _unitOfWork.BackgroundJobRepository.GetFirst(x => x.Id == id);
                response.Message = "Record not found.";
                if (adminQuiz != null)
                {
                    var result = await _unitOfWork.BackgroundJobRepository.Delete(adminQuiz.Id);
                    if (result != null)
                    {
                        response.Success = true;
                        response.Message = "Job has been deleted successfully.";
                    }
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
        #region Quiz Analytics
        [HttpGet("GetQuizAnalyticsById")]
        public async Task<ServiceResponse<AnalyticsModel>> GetQuizAnalyticsById(string id)
        {
            ServiceResponse<AnalyticsModel> response = new ServiceResponse<AnalyticsModel>();
            try
            {
                var quiz =await _unitOfWork.CreateQuizRepository.GetFirst(x => x.QuizUniqueId == id);
                var users =await _unitOfWork.QuizRecordRepository.GetAll(x => x.QuizUniqueId == id);
                var adminNotifications =await _unitOfWork.AdminNotificationRepository.GetAll(x => x.CampaignUniqueId == id);
                var notifyTypes =await _unitOfWork.NotifyTypeRepository.GetAll();
                response.Message = "Campaign Analytics not found.";
                if (quiz != null)
                {
                    var notifyScheduleList = (from x in adminNotifications.ToList()
                                              join y in notifyTypes.ToList()
                                              on x.NotifyTypeId equals y.Id
                                              select new NotifyScheduleModel
                                              {
                                                  NotifyTypeName = y.Name,
                                                  StartDate = x.DateCreated.ToString(),
                                                  EndDate = x.EndDate.ToString()
                                              }).ToList();
                    response.Data = new AnalyticsModel()
                    {
                        StartDate = quiz.StartDate.ToString(),
                        EndDate = quiz.ExpiryDate.ToString(),
                        Enrolled = users.ToList().Count,
                        NotifyScheduleList = notifyScheduleList
                    };
                    response.Success = true;
                    response.Message = "Campaign Analytics Data.";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
            }
            
            return response;
        }
        #endregion
        #region Postmark Webhook
        [HttpPost("BounceWebhook")]
        public async Task BounceWebhook()
        {
            string json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            if (!string.IsNullOrEmpty(json))
            {
                var eve = JsonConvert.DeserializeObject<object>(json);
            }
        }
        #endregion
    }
}
