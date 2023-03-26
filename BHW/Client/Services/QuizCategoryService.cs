using BHW.Client.Extensions;
using BHW.Client.PaginationModels;
using BHW.Common.DTO.QuizCategoriesDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using Microsoft.AspNetCore.Components;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;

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
        public async Task<QuizCategories> GetQuizCategory(Int64 id)
        {
            string uri = APIURL.GetQuizCategoryUrl + Convert.ToString(id);
            var quizCategoryData = await _httpService.Get<ServiceResponse<QuizCategories>>(uri);
            return quizCategoryData.Data;
        }
        public async Task<QuizCategories> Add(QuizCategoriesDto quizCategories)
        {
            string uri =APIURL.AddCatgoryUrl;
            var data = await _httpService.Post<Task<QuizCategories>>(uri, quizCategories);
            return data.Result;
        }

        public async Task<List<QuizCategories>> GetQuizCategories(Pagination page)
        {
            try
            {
                //?PageNumber=1&PageSize=10
                string uri = APIURL.GetAllQuizCategoriesUrl;
                uri = uri + "?PageNumber=" + page.index + "&PageSize=" + page.take;
                var quizCategoryData = await _httpService.Get<ServiceResponse<List<QuizCategories>>>(uri);
                return quizCategoryData.Data.ToList();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
