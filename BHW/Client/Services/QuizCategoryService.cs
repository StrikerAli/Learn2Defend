using BHW.Client.Extensions;
using BHW.Client.PaginationModels;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.QuizCategoriesDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using Microsoft.AspNetCore.Components;

namespace BHW.Client.Services
{
    public class QuizCategoryService : IQuizCategoryService
    {
        private IHttpService _httpService;
        private ILocalStorageServices _localStorageService;
        private NavigationManager _navigationManager;
        public QuizCategoryService(IHttpService httpService,
            ILocalStorageServices localStorageService,
            NavigationManager navigationManager)
        {
            _httpService = httpService;
            _localStorageService = localStorageService;
            _navigationManager = navigationManager;
            QuizCategory = new QuizCategories();
        }

        public QuizCategories QuizCategory { get; private set; }

        public Task Add(QuizCategoriesDto quizCategories)
        {
            throw new NotImplementedException();
        }

        public Task Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<QuizCategories>> Get(Pagination page)
        {
            try
            {
                string uri = "api/v1/Quiz/All/QuizQuestion";
                uri = uri + "?PageNumber=" + page.index + "&PageSize=" + page.take;
                var quizData = await _httpService.Get<ServiceResponse<List<QuizCategories>>>(uri);
                return quizData.Data.ToList();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public Task<QuizCategories> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task Initialize()
        {
            throw new NotImplementedException();
        }

        public Task Update(QuizCategories quizCategories)
        {
            throw new NotImplementedException();
        }
    }
}
