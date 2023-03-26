using BHW.Client.Extensions;
using BHW.Client.PaginationModels;
using BHW.Client.Services.Interface;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.QueryResource.APIUrls;
using Microsoft.AspNetCore.Components;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;

namespace BHW.Client.Services
{
    public class QuizAnswerService : IQuizAnswerService
    {
        private IHttpService _httpService;
        private ILocalStorageServices _localStorageService;
        private NavigationManager _navigationManager;

        public QuizAnswerService(IHttpService httpService, ILocalStorageServices localStorageServices, NavigationManager navigationManager)
        {
            _httpService = httpService;
            _localStorageService = localStorageServices;
            _navigationManager = navigationManager;
            QuizesAnswers = new QuizesAnswers();
        }

        public QuizesAnswers QuizesAnswers { get; private set; }

        public Task AddQuizesAnswers(QuizesAnswers quizesAnswers)
        {
            throw new NotImplementedException();
        }

        public Task DeleteQuizesAnswers(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<QuizesAnswers>> GetQuizesAnswers(Pagination page)
        {
            try
            {
                string uri = APIURL.GetQuizAnswerUrl;
                uri = uri + "?PageNumber=" + page.index + "&PageSize=" + page.take;
                ServiceResponse<List<QuizesAnswers>> quizData = await _httpService.Get<ServiceResponse<List<QuizesAnswers>>>(uri);
                return quizData.Data.ToList();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public Task<QuizesAnswers> GetQuizesAnswers(int id)
        {
            throw new NotImplementedException();
        }

        public Task Initialize()
        {
            throw new NotImplementedException();
        }

        public Task UpdateQuizesAnswers(QuizesAnswers quizesAnswers)
        {
            throw new NotImplementedException();
        }
    }
}
