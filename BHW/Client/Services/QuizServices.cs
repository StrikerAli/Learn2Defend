using BHW.Client.Extensions;
using BHW.Client.PaginationModels;
using BHW.Common.DTO.QuizCategoriesDTO;
using BHW.Common.DTO.QuizDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.QueryResource.APIUrls;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using System;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BHW.Client.Services
{
    public class QuizServices : IQuizServices
    {

        private IHttpService _httpService;
        private ILocalStorageServices _localStorageService;
        private NavigationManager _navigationManager;
        //private IToastService _toastService;



        public QuizServices(IHttpService httpService,
            ILocalStorageServices localStorageService,
            NavigationManager navigationManager)
        {
            _httpService = httpService;
            _localStorageService = localStorageService;
            _navigationManager = navigationManager;
            Quizes = new Quiz();
        }

        public Quiz Quizes { get; private set; }

        public async Task<ServiceResponse<string>> AddQuiz(QuizDTO args)
        {
            string url = "/api/v1/Quiz/Add";
            var result = await _httpService.Post<ServiceResponse<string>>(url, args);
            return result;

        }

        public Task DeleteQuiz(Int64 id)
        {
            throw new NotImplementedException();
        }

        public async Task<Quiz> GetQuiz(Int64 id)
        {
            string uri = "api/v1/Quiz/GetById/" + Convert.ToString(id);
            var quizData = await _httpService.Get<ServiceResponse<Quiz>>(uri);
            return quizData.Data;
        }

        public async Task<List<Quiz>> GetQuiz(Pagination page)
        {
            try
            {
                //?PageNumber=1&PageSize=10
                string uri = "api/v1/Quiz/All/Quiz";
                uri = uri + "?PageNumber=" + page.index + "&PageSize=" + page.take;
                var quizData = await _httpService.Get<ServiceResponse<List<Quiz>>>(uri);
                return quizData.Data.ToList();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

        public Task Initialize()
        {
            throw new NotImplementedException();
        }

        public async Task<Quiz> UpdateQuiz(QuizDTO args, Int64 id)
        {
            //Update-Quiz/{Id}
            Quiz quiz = new Quiz()
            {
                Id = id,
                Title = args.Title,
                Description = args.Description
            };
            string uri = "api/v1/Quiz/Update-Quiz";
            var quizData = await _httpService.Put<ServiceResponse<Quiz>>(uri, quiz);
            return quizData.Data;
        }

        public async Task<QuizCategories> Add(QuizCategoriesDto quizCategories)
        {
            string uri = "api/v1/Quiz/Add-Quiz-category";
            var data = await _httpService.Post<Task<QuizCategories>>(uri, quizCategories);
            return data.Result;
        }
        
        public async Task<QuizQuestionTypes> AddQuizType(QuizTypeDto quizCategories)
        {
            string uri = "api/v1/Quiz/Add-Quiz-type";
            var data = await _httpService.Post<Task<QuizQuestionTypes>>(uri, quizCategories);
            return data.Result;
        }

        public async Task<List<QuizCategories>> GetAllQuizCategories(string input)
        {
            try
            {
                //?PageNumber=1&PageSize=10
                string uri = "api/v1/Quiz/All/Quiz-Categories";
                var quizData = await _httpService.Get<ServiceResponse<List<QuizCategories>>>(uri);
                return quizData.Data;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public async Task<List<QuizQuestionTypes>> GetAllQuizTypes(string input)
        {
            try
            {
                string uri = "api/v1/Quiz/All/Quiz-Types";
                var quizData = await _httpService.Get<ServiceResponse<List<QuizQuestionTypes>>>(uri);
                return quizData.Data;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        public async Task<ServiceResponse<string>> UpdateQuizQuestions(QuizQuestionDTO quizQuestion)
        {
            string uri = "api/v1/Quiz/UpdateQuizQuiestions";
            var response = await _httpService.Post<ServiceResponse<string>>(uri, quizQuestion);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteQuizById(int id)
        {
            string uri = "api/v1/Quiz/DeleteQuizById?id="+id;
            var response = await _httpService.Delete<ServiceResponse<string>>(uri);
            return response;
        }
    }
}
