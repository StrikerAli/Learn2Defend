using BHW.Client.Extensions;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.NotificationDTO;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.UserDTO;
using BHW.Common.ResponseModel;
using BHW.Common.VM;
using BHW.Data.Infrastructure.Entities;
using BHW.QueryResource.APIUrls;
using Microsoft.AspNetCore.Components;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
namespace BHW.Client.Services
{
    public class UserServices : IUserServices
    {
        private readonly NavigationManager _navigationManager;
        private readonly IHttpService _httpService;
        private readonly HttpClient _httpClient;
        public UserServices(IHttpService httpService, HttpClient httpClient)
        {
            _httpService = httpService;
            _httpClient = httpClient;
        }

        #region Admin User
        public async Task<ServiceResponse<string>> SaveAdminUser(AdminUserDTO data)
        {
            string url = APIURL.SaveAdminUser;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateAdminUser(AdminUserDTO data)
        {
            string url = APIURL.UpdateAdminUser;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateUserPassword(PasswordDTO data)
        {
            string url = APIURL.UpdateUserPassword;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteAdminUserById(int Id)
        {
            string url = APIURL.DeleteAdminUserById + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<AdminUserDTO>> GetAllAdminUsers()
        {
            string url = APIURL.GetAllAdminUsers;
            ServiceResponse<List<AdminUserDTO>> response = await _httpService.Get<ServiceResponse<List<AdminUserDTO>>>(url);
            return response.Data;
        }
        #endregion

        #region User Group
        public async Task<ServiceResponse<string>> SaveUserGroup(UserGroup data)
        {
            string url = APIURL.SaveUserGroup;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateUserGroup(UserGroup data)
        {
            string url = APIURL.UpdateUserGroup;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteUserGroupById(long Id)
        {
            string url = APIURL.DeleteUserGroupById + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<UserGroup>> GetAllUserGroups()
        {
            string url = APIURL.GetAllUserGroups;
            ServiceResponse<List<UserGroup>> response = await _httpService.Get<ServiceResponse<List<UserGroup>>>(url);
            return response.Data;
        }
        #endregion

        #region User Department
        public async Task<ServiceResponse<string>> SaveUserDepartment(UserDepartment data)
        {
            string url = APIURL.SaveUserDepartment;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateUserDepartment(UserDepartment data)
        {
            string url = APIURL.UpdateUserDepartment;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteUserDepartmentById(long Id)
        {
            string url = APIURL.DeleteUserDepartmentById + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<UserDepartment>> GetAllUserDepartments()
        {
            string url = APIURL.GetAllUserDepartments;
            ServiceResponse<List<UserDepartment>> response = await _httpService.Get<ServiceResponse<List<UserDepartment>>>(url);
            return response.Data;
        }
        #endregion

        #region User Designation
        public async Task<ServiceResponse<string>> SaveUserDesignation(UserDesignation data)
        {
            string url = APIURL.SaveUserDesignation;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateUserDesignation(UserDesignation data)
        {
            string url = APIURL.UpdateUserDesignation;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteUserDesignationById(long Id)
        {
            string url = APIURL.DeleteUserDesignationById + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<UserDesignation>> GetAllUserDesignations()
        {
            string url = APIURL.GetAllUserDesignations;
            ServiceResponse<List<UserDesignation>> response = await _httpService.Get<ServiceResponse<List<UserDesignation>>>(url);
            return response.Data;
        }
        #endregion

        #region Import Users
        public async Task<ServiceResponse<string>> ImportUsersByAdmin(ImportUserDTO data)
        {
            string url = APIURL.ImportUsersByAdmin;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
        #endregion

        #region Notification Type
        public async Task<ServiceResponse<string>> SaveNotificationType(NotificationType data)
        {
            string url = APIURL.SaveNotificationType;
            ServiceResponse<string> response = await _httpService.Post<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateNotificationType(NotificationType data)
        {
            string url = APIURL.UpdateNotificationType;
            ServiceResponse<string> response = await _httpService.Put<ServiceResponse<string>>(url, data);
            return response;
        }
        public async Task<ServiceResponse<string>> DeleteNotificationTypeById(long Id)
        {
            string url = APIURL.DeleteNotificationTypeById + Id;
            ServiceResponse<string> response = await _httpService.Delete<ServiceResponse<string>>(url);
            return response;
        }
        public async Task<List<NotificationType>> GetAllNotificationTypesList()
        {
            string url = APIURL.GetAllNotificationTypesList;
            ServiceResponse<List<NotificationType>> response = await _httpService.Get<ServiceResponse<List<NotificationType>>>(url);
            return response.Data;
        }
        #endregion
        #region Save Admin Notification
        public async Task<ServiceResponse<long>> SaveAdminNotification(AdminNotifyDTO data)
        {
            string url = APIURL.SaveAdminNotification;
            ServiceResponse<long> response = await _httpService.Post<ServiceResponse<long>>(url, data);
            return response;
        }
        #endregion
        #region User Dashboard
        public async Task<ServiceResponse<UserDashboardVM>> GetUserDashboardDataById(long Id)
        {
            string url = APIURL.GetUserDashboardDataById + Id;
            ServiceResponse<UserDashboardVM> response = await _httpService.Get<ServiceResponse<UserDashboardVM>>(url);
            return response;
        }
        #endregion
    }
}
