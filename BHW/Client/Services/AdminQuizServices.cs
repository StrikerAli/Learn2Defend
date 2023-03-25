using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
using QuizCategory = BHW.Data.Infrastructure.Entities.QuizCategories;

namespace BHW.Client.Services
{
    public class AdminQuizServices   :IAdminQuiz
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
                string url = "https://localhost:7061/api/AdminQuiz/SaveQuiz";
                var result = await _httpService.Post<ServiceResponse<string>>(url, data);
                return result;
        }
    }
}
