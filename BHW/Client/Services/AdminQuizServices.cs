using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.AdminModels;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.EmployeeQuizDTO;
using BHW.Common.DTO.QuizDTO;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Common.VM;
using BHW.Data.Infrastructure.Entities;
using Microsoft.AspNetCore.Components;
using System.Diagnostics;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
using QuizCategory = BHW.Data.Infrastructure.Entities.QuizCategories;

namespace BHW.Client.Services
{
    public class AdminQuizServices : IAdminQuiz
    {
        private readonly NavigationManager _navigationManager;
        private readonly IHttpService _httpService;
        private readonly HttpClient _httpClient;
        public AdminQuizServices(IHttpService httpService, HttpClient httpClient)
        {
            _httpService = httpService;
            _httpClient = httpClient;
        }

        public async Task<ServiceResponse<List<DeliveryStatus>>> SaveCreateQuiz(CreateQuizDTO data)
        {
            string url = APIURL.CreateQuiz;
            var result = await _httpService.Post<ServiceResponse<List<DeliveryStatus>>>(url, data);
            return result;
        }
        public async Task<ServiceResponse<QuestionsVM>> GetAllQuestions(string quId)
        {
            ServiceResponse<QuestionsVM> response = new ServiceResponse<QuestionsVM>();
            response.Data = new QuestionsVM();
            QuizQuestionDTO questionDTO = new QuizQuestionDTO();
            try
            {
                string url = APIURL.GetCreateQuizById + quId;
                var adminQuiz = await _httpService.Get<ServiceResponse<CreateQuiz>>(url);
                if (adminQuiz.Success)
                {
                    response.Data.AdminQuizDto = new CreateQuizDTO
                    {
                        AdminUserID = (int)adminQuiz.Data.AdminUserID,
                        ExpiryDate = adminQuiz.Data.ExpiryDate,
                        ReleaseGrade = adminQuiz.Data.ReleaseGrade,
                        RequiredQuestions = adminQuiz.Data.RequiredQuestions,
                        SubmitMessage = adminQuiz.Data.SubmitMessage,
                        PassingPercentage = adminQuiz.Data.PassingPercentage,
                        AllowSubmission = adminQuiz.Data.AllowSubmission

                    };

                    string url2 = APIURL.GetQuizByCategoryId + adminQuiz.Data.CategoryId;
                    var quizObj = await _httpService.Get<ServiceResponse<Quiz>>(url2);

                    response.Data.QuizDto = new QuizDTO()
                    {
                        Title = quizObj.Data.Title,
                        Description = quizObj.Data.Description,
                        Icon = quizObj.Data.Icon,
                    };
                    string url3 = APIURL.GetAllQuestionsById + adminQuiz.Data.NumberOfQuestions;
                    var questionsList = await _httpService.Get<ServiceResponse<List<QuizQuestions>>>(url3);
                    var questions = questionsList.Data.Where(x => x.QuizId == quizObj.Data.Id).ToList();
                    if (adminQuiz.Data.ShuffleQuestions)
                    {
                        questions = Shuffle(questions);
                    }
                    string url4 = APIURL.GetAllAnswers;
                    var getAnswers = await _httpService.Get<ServiceResponse<List<QuizesAnswers>>>(url4);
                    foreach (var question in questions)
                    {
                        string base64Image = string.Empty;
                        if (question.QuizQuestionImageId != 0 && question.QuizQuestionImageId != null)
                        {
                            string getImagrUrl = APIURL.GetImageById + question.QuizQuestionImageId;
                            var imgResponse = await _httpService.Get<ServiceResponse<string>>(getImagrUrl);
                            if (imgResponse.Success)
                            {
                                base64Image = "data:image/png;base64," + imgResponse.Data;
                            }
                        }
                        questionDTO = new QuizQuestionDTO();
                        var answers = getAnswers.Data.Where(x => x.QuizQuestionId == question.Id).ToList();
                        questionDTO.Question = question.Questions;
                        questionDTO.QuestionId = (int)question.Id;
                        questionDTO.Base64Image = base64Image;
                        questionDTO.YouTubeVideoLink = question.VideoUrl;
                        questionDTO.AnserAnswers = answers.Select(x => new OptionsDTO
                        {
                            Id = (int)x.Id,
                            Answer = x.Answer,
                            IsCorrectAnswer = x.IsCorrectAnswer
                        }).ToList();
                        response.Data.QuizQuestionsList.Add(questionDTO);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return response;
        }
        private static List<QuizQuestions> Shuffle(List<QuizQuestions> list)
        {
            Random rng = new Random();
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                QuizQuestions value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
            return list;
        }
        public async Task<ServiceResponse<string>> SaveEmployeeQuiz(QuizRecordDTO quizRecord)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            string url = APIURL.SaveEmployeeQuiz;
            var result = await _httpService.Post<ServiceResponse<string>>(url, quizRecord);
            return result;
        }
        public async Task<ServiceResponse<QuizRecordDTO>> GetEmployeeRecordById(string empId)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            string url = APIURL.GetEmployeeRecordById + empId;
            var result = await _httpService.Get<ServiceResponse<QuizRecordDTO>>(url);
            return result;
        }
        public async Task<ServiceResponse<QuizRecordDTO>> GetEmployeeRecordByEmail(string email)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            string url = APIURL.GetEmployeeRecordByEmail + email;
            var result = await _httpService.Get<ServiceResponse<QuizRecordDTO>>(url);
            return result;
        }
        public async Task<ServiceResponse<List<CreateQuizDTO>>> GetAllAdminQuizList()
        {
            string url = APIURL.GetAllAdminQuizes;
            return await _httpService.Get<ServiceResponse<List<CreateQuizDTO>>>(url);
        }
        public async Task<ServiceResponse<List<QuizRecord>>> GetQuizReportDetails(string uniqueId)
        {
            string url = APIURL.GetQuizReportDetails + uniqueId;
            return await _httpService.Get<ServiceResponse<List<QuizRecord>>>(url);
        }
        public async Task<ServiceResponse<string>> SendReportEmail(string email,string quizUniqueId)
        {
            SendEmailDTO emailDTO = new SendEmailDTO()
            {
                Email = email,
                QuizUniqueId = quizUniqueId
            };
            string url = APIURL.SendEmployeeReportEmailUrl;
            return await _httpService.Post<ServiceResponse<string>>(url, emailDTO);
        }
        public async Task<ServiceResponse<QuestionsVM>> DisplayQuizQuestions(int Id)
        {
            ServiceResponse<QuestionsVM> response = new ServiceResponse<QuestionsVM>();
            response.Data = new QuestionsVM();
            QuizQuestionDTO questionDTO = new QuizQuestionDTO();
            try
            {
                    string url3 = APIURL.GetAllQuizQuestionsDisplay;
                    var questionsList = await _httpService.Get<ServiceResponse<List<QuizQuestions>>>(url3);
                    var questions = questionsList.Data.Where(x => x.QuizId == Id).ToList();
                    string url4 = APIURL.GetAllAnswers;
                    var getAnswers = await _httpService.Get<ServiceResponse<List<QuizesAnswers>>>(url4);
                    foreach (var question in questions)
                    {
                        string base64Image = string.Empty;
                        if (question.QuizQuestionImageId != 0 && question.QuizQuestionImageId != null)
                        {
                            string getImagrUrl = APIURL.GetImageById + question.QuizQuestionImageId;
                            var imgResponse = await _httpService.Get<ServiceResponse<string>>(getImagrUrl);
                            if (imgResponse.Success)
                            {
                                base64Image = "data:image/png;base64," + imgResponse.Data;
                            }
                        }
                        questionDTO = new QuizQuestionDTO();
                        var answers = getAnswers.Data.Where(x => x.QuizQuestionId == question.Id).ToList();
                        questionDTO.Question = question.Questions;
                        questionDTO.QuestionId = (int)question.Id;
                        questionDTO.Base64Image = base64Image;
                        questionDTO.YouTubeVideoLink = question.VideoUrl;
                        questionDTO.AnserAnswers = answers.Select(x => new OptionsDTO
                        {
                            Id = (int)x.Id,
                            Answer = x.Answer,
                            IsCorrectAnswer = x.IsCorrectAnswer
                        }).ToList();
                        response.Data.QuizQuestionsList.Add(questionDTO);
                    }
                
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return response;
        }
        public async Task<ServiceResponse<string>> DeleteAdminQuizById(string id)
        {
            string uri = APIURL.DeleteAdminQuizById+ id;
            var response = await _httpService.Delete<ServiceResponse<string>>(uri);
            return response;
        }
        public async Task<ServiceResponse<List<DeliveryStatus>>> SaveAdminCourse(AdminCourseDTO req)
        {
            string url = APIURL.SaveAdminTrainingCourse;
            req.CSVFILE = req.CSVFILE ?? "";
            req.Emails = req.Emails ?? "";
            req.CategoryName = req.CategoryName ?? "";
            req.CourseUniqueId = req.CourseUniqueId ?? "";
            return await _httpService.Post<ServiceResponse<List<DeliveryStatus>>>(url,req);
        }

        #region Admin Schedule Jobs
        public async Task<ServiceResponse<List<AdminScheduleJob>>> GetAllAdminScheduleJobs()
        {
            string url = APIURL.GetAlladminScheduleJobs;
            return await _httpService.Get<ServiceResponse<List<AdminScheduleJob>>>(url);
        }

        public async Task<ServiceResponse<string>> DeleteAdminScheduleJobById(int id)
        {
            string uri = APIURL.DeleteAdminScheduleJobById + id;
            var response = await _httpService.Delete<ServiceResponse<string>>(uri);
            return response;
        }
        #endregion
        #region Quiz Analytics
        public async Task<ServiceResponse<AnalyticsModel>> GetCampaignAnalytics(string id)
        {
            ServiceResponse<AnalyticsModel> response = new ServiceResponse<AnalyticsModel>();
            string url = APIURL.GetQuizAnalyticsById + id;
            var result = await _httpService.Get<ServiceResponse<AnalyticsModel>>(url);
            return result;
        }
        public async Task<ServiceResponse<AnalyticsModel>> GetTrainingAnalytics(string id)
        {
            ServiceResponse<AnalyticsModel> response = new ServiceResponse<AnalyticsModel>();
            string url = APIURL.GetTrainingAnalyticsById + id;
            var result = await _httpService.Get<ServiceResponse<AnalyticsModel>>(url);
            return result;
        }
        #endregion
    }
}
