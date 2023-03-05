using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using Microsoft.AspNetCore.Components;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;   

namespace BHW.Client.Services
{
    public class AdminQuizServices   :IAdminQuiz
    {
        private readonly NavigationManager _navigationManager;
        private readonly IHttpService _httpService;
        public AdminQuizServices(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task<ServiceResponse<string>> SaveCreateQuiz(CreateQuizDTO data)
        {
            
            try
            {
                string url = APIURL.CreateQuiz;
               var response = await _httpService.Post<ServiceResponse<string>>(url, data);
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
