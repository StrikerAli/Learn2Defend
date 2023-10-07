using BHW.Common.DTO.NotificationDTO;
using BHW.Common.DTO.UserDTO;
using BHW.Common.ResponseModel;
using BHW.Common.VM;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface IUserServices
    {
        // Admin User
        Task<ServiceResponse<string>> SaveAdminUser(AdminUserDTO data);
        Task<ServiceResponse<string>> UpdateAdminUser(AdminUserDTO data);
        Task<ServiceResponse<string>> UpdateUserPassword(PasswordDTO data);
        Task<ServiceResponse<string>> DeleteAdminUserById(int Id);
        Task<List<AdminUserDTO>> GetAllAdminUsers();
        // User Group
        Task<ServiceResponse<string>> SaveUserGroup(UserGroup data);
        Task<ServiceResponse<string>> UpdateUserGroup(UserGroup data);
        Task<ServiceResponse<string>> DeleteUserGroupById(long Id);
        Task<List<UserGroup>> GetAllUserGroups();

        //User Department
        Task<ServiceResponse<string>> SaveUserDepartment(UserDepartment data);
        Task<ServiceResponse<string>> UpdateUserDepartment(UserDepartment data);
        Task<ServiceResponse<string>> DeleteUserDepartmentById(long Id);
        Task<List<UserDepartment>> GetAllUserDepartments();
        //User Designation
        Task<ServiceResponse<string>> SaveUserDesignation(UserDesignation data);
        Task<ServiceResponse<string>> UpdateUserDesignation(UserDesignation data);
        Task<ServiceResponse<string>> DeleteUserDesignationById(long Id);
        Task<List<UserDesignation>> GetAllUserDesignations();

        // Import Users
        Task<ServiceResponse<string>> ImportUsersByAdmin(ImportUserDTO data);

        //Notification Type
        Task<ServiceResponse<string>> SaveNotificationType(NotificationType data);
        Task<ServiceResponse<string>> UpdateNotificationType(NotificationType data);
        Task<ServiceResponse<string>> DeleteNotificationTypeById(long Id);
        Task<List<NotificationType>> GetAllNotificationTypesList();
        //Add Admin Notification
        Task<ServiceResponse<long>> SaveAdminNotification(AdminNotifyDTO data);
        // User Dashboard
        Task<ServiceResponse<UserDashboardVM>> GetUserDashboardDataById(long Id);
    }
}
