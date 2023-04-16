using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.QuizDTO;
using BHW.Common.ResponseModel;
using BHW.Common.VM;
using BHW.Data.Infrastructure.Entities;
using Microsoft.AspNetCore.Components;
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

        public async Task<ServiceResponse<string>> SaveCreateQuiz(CreateQuizDTO data)
        {
            string url = APIURL.CreateQuiz;
            var result = await _httpService.Post<ServiceResponse<string>>(url, data);
            return result;
        }
        public async Task<ServiceResponse<QuestionsVM>> GetAllQuestions(string quId)
        {
            ServiceResponse<QuestionsVM> response = new ServiceResponse<QuestionsVM>();
            QuizQuestionDTO questionDTO = new QuizQuestionDTO();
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

                };
                string url2 = APIURL.GetQuizById + adminQuiz.Data.CategoryId;
                var quiz = _httpService.Get<ServiceResponse<Quiz>>(url);
                string url3 = APIURL.GetAllQuestionsById + adminQuiz.Data.NumberOfQuestions;
                var questions = await _httpService.Get<List<QuizQuestions>>(url);
                if (adminQuiz.Data.ShuffleQuestions)
                {
                    questions = Shuffle(questions);
                }
                foreach (var question in questions)
                {
                    string url4 = APIURL.GetAllAnswers;
                    var getAnswers = await _httpService.Get<ServiceResponse<List<QuizesAnswers>>>(url);
                    var answers = getAnswers.Data.Where(x => x.QuizQuestionId == question.Id).ToList();
                    questionDTO.Question = question.Questions;
                    questionDTO.AnserAnswers =answers.Select(x => new OptionsDTO { 
                     Answer = x.Answer,
                     IsCorrectAnswer= x.IsCorrectAnswer
                    });
                    response.Data.QuizQuestionsList.Add(questionDTO);
                }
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
    }
}
