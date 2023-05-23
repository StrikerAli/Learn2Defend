using BHW.Client.Extensions;
using BHW.Client.Pages.QuizComponent.Quizes;
using BHW.Client.Pages.QuizComponent.QuizQuestion;
using BHW.Client.PaginationModels;
using BHW.Client.Services.Interface;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.QueryResource.APIUrls;
using Microsoft.AspNetCore.Components;
using QuizQuestions = BHW.Data.Infrastructure.Entities.QuizQuestions;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
using System;
using BHW.Common.DTO.QuizDTO;

namespace BHW.Client.Services
{
    public class QuizQuestionServices : IQuizQuestionServices
    {
        private IHttpService _httpService;
        private ILocalStorageServices _localStorageService;
        private NavigationManager _navigationManager;
        public QuizQuestionServices(IHttpService httpService,
            ILocalStorageServices localStorageService,
            NavigationManager navigationManager)
        {
            _httpService = httpService;
            _localStorageService = localStorageService;
            _navigationManager = navigationManager;
            QuizQuestion = new QuizQuestions();
        }

        public QuizQuestions QuizQuestion { get; private set; }

        public Task Add(QuizQuestions quizQuestions)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<string>> Delete(int id)
        {
            string url = "/api/v1/Quiz/DeleteSingleQuestionById?Id=" + id;
            var response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }

        public async Task<List<QuizQuestions>> Get(Pagination page)
        {
            try
            {
                string uri =APIURL.GetAllQuestionsUrl;
                uri = uri + "?PageNumber=" + page.index + "&PageSize=" + page.take;
                var quizData = await _httpService.Get<ServiceResponse<List<QuizQuestions>>>(uri);
                return quizData.Data.ToList();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public Task<QuizQuestions> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task Initialize()
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<string>> Update(QuizQuestions quizQuestions)
        {
            QuizQuestionDTO questionDTO = new QuizQuestionDTO()
            {
                QuestionId = (int)quizQuestions.Id,
                Question = quizQuestions.Questions,
                ImageId = quizQuestions.QuizQuestionImageId,
                AnserAnswers = new List<OptionsDTO>(),
                Base64Image = "",
                YouTubeVideoLink = ""
                
            };
            string url = "/api/v1/Quiz/UpdateSingleQuestion";
            var response =await  _httpService.Post<ServiceResponse<string>>(url, questionDTO);
            return response;
        }
    }
}
