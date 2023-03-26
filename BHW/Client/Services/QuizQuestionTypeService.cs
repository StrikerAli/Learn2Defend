using BHW.Client.Extensions;
using BHW.Client.PaginationModels;
using BHW.Common.DTO.QuizDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using Microsoft.AspNetCore.Components;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;

namespace BHW.Client.Services
{
    public class QuizQuestionTypeService : IQuizQuestionTypeService
    {

        private IHttpService _httpService;
        private ILocalStorageServices _localStorageService;
        private NavigationManager _navigationManager;


        public QuizQuestionTypeService(IHttpService httpService,
            ILocalStorageServices localStorageService,
            NavigationManager navigationManager)
        {
            _httpService = httpService;
            _localStorageService = localStorageService;
            _navigationManager = navigationManager;
            QuizQuestionTypes = new QuizQuestionTypes();
        }

        public QuizQuestionTypes QuizQuestionTypes { get; private set; }
        public async Task<QuizQuestionTypes> Add(QuizQuestionDTO quizQuestionDto)
        {
            string uri = APIURL.AddQuestionsTypeUrl;
            var data = await _httpService.Post<Task<QuizQuestionTypes>>(uri, quizQuestionDto);
            return data.Result;
        }

        public async Task<List<QuizQuestionTypes>> GetQuizQuestionTypes(Pagination page)
        {
            try
            {
                //?PageNumber=1&PageSize=10
                string uri =APIURL.GetQuizQuestionTypesUrl;
                var QuizQuestionTypeData = await _httpService.Get<ServiceResponse<List<QuizQuestionTypes>>>(uri);
                return QuizQuestionTypeData.Data;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
