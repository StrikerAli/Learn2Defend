using BHW.Client.Services.Interface;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.ResponseModel;
using Microsoft.AspNetCore.Components;

namespace BHW.Client.Services
{
    public class AdminQuizServices   :IAdminQuiz
    {
        private readonly NavigationManager _navigationManager;
        private readonly HttpClient _httpClient;
        public AdminQuizServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<ServiceResponse<string>> SaveCreateQuiz(CreateQuiz data)
        {
            
        }
    }
}
