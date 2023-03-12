using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;   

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
            
            try
            {
                ServiceResponse<string> response = new ServiceResponse<string>();
                string url = "https://localhost:7061/api/AdminQuiz/SaveQuiz";
                var result = await _httpService.Post<ServiceResponse<string>>(url, data);
                //var result = _httpClient.PostAsJsonAsync(url, data);
                return response;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<string> Test()
        {

            try
            {
                string url = "http://localhost:5246/api/AdminQuiz/Test";
                var response = await _httpService.Get<string>(url);
                return response;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
