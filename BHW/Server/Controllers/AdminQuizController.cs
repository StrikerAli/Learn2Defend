using BHW.Common.DTO;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.EmployeeDTO;
using BHW.Common.DTO.EmployeeQuizDTO;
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
using System;
using System.IO;
using System.Security.Claims;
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
        public AdminQuizController(IUnitOfWork unitOfWork, ILogger<QuizController> logger, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _config = config;
            rootDirectory = @"C:\Learn2DefendData\";
        }
        #region Admin Create Quiz

        [HttpPost("SaveQuiz")]
        public async Task<ActionResult<ServiceResponse<string>>> SaveCreateQuiz([FromBody] CreateQuizDTO data)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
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
                        PassingPercentage = data.PassingPercentage
                    };
                    //Create Quiz link
                    quizLink = APIURL.BaseUrl + "TakeQuiz/" + guid.ToString() + "/";
                    string link = "Click the below link to start quiz \n" + quizLink;
                    //Save Create Quiz in Database
                    //var result = await _unitOfWork.AdminRepositrory.SaveCreateQuiz(obj);
                    var result = await _unitOfWork.CreateQuizRepository.Add(obj);
                    //send Emails To Employees
                    if (result.Success && data.Emails.Any())
                    {
                        string emails = data.Emails.Replace(";", ",").Replace(" ", ",").Replace("\n", ",");
                        var emailsList = emails.Split(',');
                        foreach (var email in emailsList)
                        {
                            string linkUrl = string.Empty;
                            Guid uid = Guid.NewGuid();
                            linkUrl = link + uid.ToString();
                            QuizRecord employee = new QuizRecord()
                            {
                                EmployeeEmail = email,
                                UserUniqueId = uid.ToString(),
                                QuizUniqueId =  obj.QuizUniqueId,
                                Link = linkUrl
                            };
                            var emp = await _unitOfWork.QuizRecordRepository.Add(employee);
                            if (data.IsSchedule)
                            {
                                BackgroundJob job = new()
                                {
                                    ModuleType = Convert.ToInt32(ModuleType.QuizModule),
                                    CampaignUniqueId = obj.QuizUniqueId,
                                    StartDate = Convert.ToDateTime(data.StartDate),
                                    IsSend = false
                                };
                                var background = _unitOfWork.BackgroundJobRepository.Add(job);
                                response.Message = "Quiz link has been shedule.";
                                response.Success = true;
                            }
                            else
                            {
                                EmailServices.SendEmail(_config, linkUrl, email, "Quiz Link");
                                response.Message = "Quiz link has been sent.";
                                response.Success = true;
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
                                string linkUrl = string.Empty;
                                Guid uid = Guid.NewGuid();
                                linkUrl = link + uid.ToString();
                                QuizRecord employee = new QuizRecord()
                                {
                                    EmployeeEmail = email,
                                    UserUniqueId = uid.ToString(),
                                    Link = linkUrl
                                };
                                var emp = await _unitOfWork.QuizRecordRepository.Add(employee);
                                if (data.IsSchedule)
                                {
                                    BackgroundJob job = new()
                                    {
                                        ModuleType = Convert.ToInt32(ModuleType.QuizModule),
                                        CampaignUniqueId = obj.QuizUniqueId,
                                        StartDate = Convert.ToDateTime(data.StartDate),
                                        IsSend = false
                                    };
                                    var background = _unitOfWork.BackgroundJobRepository.Add(job);
                                    response.Message = "Quiz link has been schedule.";
                                    response.Success = true;
                                }
                                else
                                {
                                    EmailServices.SendEmail(_config, linkUrl, email, "Quiz Link");
                                    response.Message = "Quiz link has been sent.";
                                    response.Success = true;
                                }

                            }
                        }
                    }
                    else if (string.IsNullOrWhiteSpace(data.CSVFILE) && string.IsNullOrWhiteSpace(data.Emails))
                    {
                        link = "Here is the quiz link copy and share to respective members \n" + quizLink;
                        EmailServices.SendEmail(_config, link, "anwarlord@hotmail.com", "Quiz Link");
                        response.Data = quizLink;
                        response.Message = "QuizLink";
                        response.Success = true;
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
                response.Data = _unitOfWork.CreateQuizRepository.GetAll().Where(x => x.QuizUniqueId == id).FirstOrDefault();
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
                    var quiz = _unitOfWork.QuizRecordRepository.GetAll().Where(x => x.UserUniqueId == recordDTO.UserUniqueId).FirstOrDefault();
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
                var quizRecord = _unitOfWork.QuizRecordRepository.GetAll().Where(x => x.UserUniqueId == encodedId).FirstOrDefault();
                if (quizRecord != null)
                {
                    response.Data = new QuizRecordDTO()
                    {
                        EmployeeEmail = quizRecord.EmployeeEmail,
                        FullName = quizRecord.FullName,
                        IsSubmitted = quizRecord.IsSubmitted,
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
        [HttpGet("GetEmployeeRecordByEmail")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<QuizRecordDTO>>> GetEmployeeRecordByEmail(string email)
        {
            ServiceResponse<QuizRecordDTO> response = new ServiceResponse<QuizRecordDTO>();
            try
            {
                var quizRecord = _unitOfWork.QuizRecordRepository.GetAll().Where(x => x.EmployeeEmail == email).FirstOrDefault();
                if (quizRecord != null)
                {
                    response.Data = new QuizRecordDTO()
                    {
                        EmployeeEmail = quizRecord.EmployeeEmail,
                        IsSubmitted = quizRecord.IsSubmitted,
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
                var quizList = _unitOfWork.CreateQuizRepository.GetAll().ToList();
                var categories = _unitOfWork.QuizCategoryRepository.GetAll().ToList();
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
                                         PassingPercentage = q.PassingPercentage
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
                var quizList = _unitOfWork.QuizRecordRepository.GetAll().ToList();
                var createQuizList = quizList.Where(x => x.QuizUniqueId == quizUniqueId).ToList();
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
                var empReportList = _unitOfWork.QuizRecordRepository.GetAll().ToList();
                var report = empReportList.FirstOrDefault(x => x.EmployeeEmail == req.Email && x.QuizUniqueId == req.QuizUniqueId);
                var createQuiz = _unitOfWork.CreateQuizRepository.GetAll().FirstOrDefault(x => x.QuizUniqueId == req.QuizUniqueId);
                var quizCategory = _unitOfWork.QuizRepository.GetAll().FirstOrDefault(x => x.CategoryId == createQuiz.CategoryId);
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
                var adminQuiz = _unitOfWork.CreateQuizRepository.GetAll().FirstOrDefault(x=> x.QuizUniqueId == id);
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
        public async Task<ServiceResponse<string>> SaveAdminCourse(AdminCourseDTO data)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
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
                        VideoId = data.VideoId
                    };
                    //Create Quiz link
                    quizLink = APIURL.BaseUrl + "TakeTraining/" + guid.ToString() + "/";
                    string link = "Click the below link to start training \n" + quizLink;
                    //Save admin setup course in Database
                    var result = await _unitOfWork.AdminCourseRepository.Add(obj);
                    //send Emails To Employees
                    if (result.Success && data.Emails.Any())
                    {
                        string emails = data.Emails.Replace(";", ",").Replace(" ", ",").Replace("\n", ",");
                        var emailsList = emails.Split(',');
                        foreach (var email in emailsList)
                        {
                            string linkUrl = string.Empty;
                            Guid uid = Guid.NewGuid();
                            linkUrl = link + uid.ToString();
                            TrainingRecord employee = new TrainingRecord()
                            {
                                EmployeeEmail = email,
                                UserUniqueId = uid.ToString(),
                                CourseUniqueId = obj.CourseUniqueId,
                                Link = linkUrl
                            };
                            var emp = await _unitOfWork.TrainingRecordRepository.Add(employee);
                            if (data.IsSchedule)
                            {
                                BackgroundJob job = new()
                                {
                                    ModuleType = Convert.ToInt32(ModuleType.TrainingModule),
                                    CampaignUniqueId = obj.CourseUniqueId,
                                    StartDate = Convert.ToDateTime(data.StartDate),
                                    IsSend = false
                                };
                                var background = _unitOfWork.BackgroundJobRepository.Add(job);
                                response.Message = "Training campaign has been schedule.";
                                response.Success = true;
                            }
                            else
                            {
                                EmailServices.SendEmail(_config, linkUrl, email, "Training Link");
                                response.Message = "Training link has been sent.";
                                response.Success = true;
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
                                string linkUrl = string.Empty;
                                Guid uid = Guid.NewGuid();
                                linkUrl = link + uid.ToString();
                                TrainingRecord employee = new TrainingRecord()
                                {
                                    EmployeeEmail = email,
                                    UserUniqueId = uid.ToString(),
                                    CourseUniqueId = obj.CourseUniqueId,
                                    Link = linkUrl
                                };
                                var emp = await _unitOfWork.TrainingRecordRepository.Add(employee);
                                if (data.IsSchedule)
                                {
                                    BackgroundJob job = new()
                                    {
                                        ModuleType = Convert.ToInt32(ModuleType.TrainingModule),
                                        CampaignUniqueId = obj.CourseUniqueId,
                                        StartDate = Convert.ToDateTime(data.StartDate),
                                        IsSend = false
                                    };
                                    var background = _unitOfWork.BackgroundJobRepository.Add(job);
                                    response.Message = "Training campaign has been schedule.";
                                    response.Success = true;
                                }
                                else
                                {
                                    EmailServices.SendEmail(_config, linkUrl, email, "Training Link");
                                    response.Message = "Training link has been sent.";
                                    response.Success = true;
                                }

                            }
                        }
                    }
                    else if (string.IsNullOrWhiteSpace(data.CSVFILE) && string.IsNullOrWhiteSpace(data.Emails))
                    {
                        link = "Here is the training link copy and share to respective members \n" + quizLink;
                        EmailServices.SendEmail(_config, link, "anwarlord@hotmail.com", "Quiz Link");
                        response.Data = quizLink;
                        response.Message = "QuizLink";
                        response.Success = true;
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
    }
}
