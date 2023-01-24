using BHW.Client.Extensions;
using BHW.Client.PaginationModels;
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

        public async Task<QuizCategories> Add(QuizCategoriesDto quizCategories)
        {
            string uri = "api/v1/AddQuizCategory/Add";
            var data = await _httpService.Post<Task<QuizCategories>>(uri, quizCategories);
            return data.Result;
        }
    }
}
