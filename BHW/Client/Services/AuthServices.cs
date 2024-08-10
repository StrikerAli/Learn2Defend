using BHW.Client.AuthProviders;
using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.AuthDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.ComponentModel.Design;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Net.Http.Headers;
using System.Net.Http;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
using System.IdentityModel.Tokens.Jwt;

namespace BHW.Client.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly IHttpService _httpService;
        private readonly ILocalStorageService _localStorageService;
        private readonly NavigationManager _navigationManager;
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly HttpClient _httpClient;
        public AuthServices(IHttpService httpService, ILocalStorageService localStorageService, NavigationManager navigationManager, AuthenticationStateProvider authStateProvider, HttpClient httpClient)
        {
            _httpService = httpService;
            _localStorageService = localStorageService;
            _navigationManager = navigationManager;
            _authStateProvider = authStateProvider;
            _httpClient = httpClient;
        }
        public async Task<ServiceResponse<string>> Login(LoginDTO req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                string url =APIURL.LoginEndPoint;
                response.Success = true;
                response = await _httpService.Post<ServiceResponse<string>>(url, req);
                if (response.Success)
                {
                    if (response.Data != null)
                    {
                        await _localStorageService.SetItemAsync("accessToken", response.Data);
                        ((AuthProvider)_authStateProvider).NotifyUserAuthentication(req.UserEmail);
                        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", response.Data);
                        var hanlder = new JwtSecurityTokenHandler();
                        var user = hanlder.ReadToken(response.Data);
                    }
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Success = false;
                response.Message = "Error! Something went wrong";
                throw;
            }
            return response;
        }
        public async Task<ServiceResponse<string>> CheckEmail(string email)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                // Assuming there's a specific endpoint to check the email
                string url = APIURL.CheckEmailEndPoint;

                string req = $"{email}";
                //Console.WriteLine(req);
                // Making a POST request to the CheckEmail endpoint
                response = await _httpService.Post<ServiceResponse<string>>(url, req);

                if (response.Success)
                {
                    // If the email is valid, you can handle additional logic here if needed
                }
                else
                {
                    response.Message = "Invalid email address.";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Success = false;
                response.Message = "Error! Something went wrong during email verification.";
                throw;
            }
            return response;
        }



        public async Task Logout()
        {
          var contain =  await _localStorageService.ContainKeyAsync("accessToken");
            if (contain)
            {
                 await _localStorageService.RemoveItemAsync("accessToken");

            }
            ((AuthProvider)_authStateProvider).NotifyUserLogout();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }
}
