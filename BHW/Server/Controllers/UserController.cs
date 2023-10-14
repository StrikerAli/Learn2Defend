using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.NotificationDTO;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.DTO.UserDTO;
using BHW.Common.Enum;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Common.VM;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.QueryResource.APIUrls;
using BHW.Server.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Template = BHW.QueryResource.Common.Templates;

namespace BHW.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        public UserController(IUnitOfWork unitOfWork, ILogger<AuthController> logger, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _config = config;
        }

        #region Admin User
        [HttpPost("SaveAdminUser")]
        public async Task<ServiceResponse<string>> SaveAdminUser(AdminUserDTO req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            try
            {
                if (req != null)
                {
                    var already =await _unitOfWork.AdminUserRepository.GetFirst(x => x.Email == req.Email);
                    if (already != null && already.Email.Any())
                    {
                        response.Success = false;
                        response.Message = "Sorry! User with this email already exists.";
                        return response;
                    }
                    AdminUser user = new AdminUser()
                    {
                        FirstName = req.FirstName,
                        LastName = req.LastName,
                        Email = req.Email,
                        Contact = req.Contact,
                        DepartmentId = req.DepartmentId,
                        DesignationId = req.DesignationId,
                        GroupId = req.GroupId,
                        Password = req.Password,
                        RoleId = req.RoleId,
                        IsComplete = true,
                        AdminId = userId
                    };
                    var result = await _unitOfWork.AdminUserRepository.Add(user);
                    if (result.Success)
                    {

                        string template = Template.AdminRegistration;
                        template = template.Replace("{FirstName}", req.FirstName);
                        template = template.Replace("{userId}", result.Data.RowId.ToString());
                        EmailServices.SendEmail(_config, template, req.Email, "Set Passowrd");
                    }
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "New user added successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpPut("UpdateAdminUser")]
        public async Task<ServiceResponse<string>> UpdateAdminUser(AdminUserDTO req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req != null)
                {
                    var adminUser =await _unitOfWork.AdminUserRepository.GetById((Int64)req.Id);
                    if (adminUser != null)
                    {
                        adminUser.FirstName = req.FirstName;
                        adminUser.LastName = req.LastName;
                        adminUser.Email = req.Email;
                        adminUser.Contact = req.Contact;
                        adminUser.DepartmentId = req.DepartmentId;
                        adminUser.DesignationId = req.DesignationId;
                        adminUser.GroupId = req.GroupId;
                        adminUser.RoleId = req.RoleId;
                        adminUser.Password = req.Password;
                        adminUser.IsComplete = req.IsComplete;
                        var result = await _unitOfWork.AdminUserRepository.Update(adminUser);
                        response.Message = "Record not updated";
                        if (result != null && result.Success)
                        {
                            response.Success = true;
                            response.Message = "User details updated successfully";
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }


        [HttpPut("UpdateUserPassword")]
        [AllowAnonymous]
        public async Task<ServiceResponse<string>> UpdateUserPassword(PasswordDTO req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req != null)
                {
                    var adminUser =await _unitOfWork.AdminUserRepository.GetByRowId(Guid.Parse(req.UserEncodedId)); ;
                    if (adminUser != null)
                    {
                        adminUser.Password = req.Password;
                        var result = await _unitOfWork.AdminUserRepository.Update(adminUser);
                        if (result.Success)
                        {
                            var systemResponse = await _unitOfWork.AuthRepository.Register(
                            new SystemUsers
                            {
                                UserName = adminUser.Email,
                                Email = adminUser.Email,
                                Phone = adminUser.Contact,
                                FullName = adminUser.FirstName + " " + adminUser.LastName,
                                RoleId = 2
                            },
                            req.Password);
                        }
                        response.Message = "Your password not updated.";
                        if (result != null && result.Success)
                        {
                            response.Success = true;
                            response.Message = "Your password has been updated successfully.";
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteAdminUserById")]
        public async Task<ServiceResponse<string>> DeleteAdminUserById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.AdminUserRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "User deleted successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetAllAdminUsers")]
        public async Task<ServiceResponse<List<AdminUserDTO>>> GetAllAdminUsers()
        {
            ServiceResponse<List<AdminUserDTO>> response = new ServiceResponse<List<AdminUserDTO>>();
            try
            {
                var users =await _unitOfWork.AdminUserRepository.GetAll();
                response.Message = "Record not found";
                if (users.Count() > 0)
                {
                    var departments =await _unitOfWork.UserDepartmentRepository.GetAll();
                    var designations =await _unitOfWork.UserDesignationRepository.GetAll();
                    var groups =await _unitOfWork.UserGroupRepository.GetAll();
                    response.Data = (from user in users
                                     join dep in departments
                                     on user.DepartmentId equals (int)dep.Id
                                     join desig in designations
                                     on user.DesignationId equals (int)desig.Id
                                     join g in groups
                                     on user.GroupId equals (int)g.Id
                                     select new AdminUserDTO
                                     {
                                         Id = (int)user.Id,
                                         FirstName = user.FirstName,
                                         LastName = user.LastName,
                                         Email = user.Email,
                                         Contact = user.Contact,
                                         DepartmentName = dep.Name,
                                         DesignationName = desig.Name,
                                         GroupName = g.Name,
                                         RoleName = user.RoleId == 2 ? "Admin" : "User",
                                         IsComplete = user.IsComplete
                                     }).ToList();
                    response.Success = true;
                    response.Message = "User List.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion

        #region User Department
        [HttpPost("SaveUserDepartment")]
        public async Task<ServiceResponse<string>> SaveUserDepartment(UserDepartment req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req.Name.Any())
                {
                    var result = await _unitOfWork.UserDepartmentRepository.Add(req);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "New department added successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpPut("UpdateUserDepartment")]
        public async Task<ServiceResponse<string>> UpdateUserDepartment(UserDepartment req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req != null)
                {
                    var department =await _unitOfWork.UserDepartmentRepository.GetById(req.Id);
                    department.Name = req.Name;
                    var result = await _unitOfWork.UserDepartmentRepository.Update(department);
                    response.Message = "Record not updated";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Department updated successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteUserDepartmentById")]
        public async Task<ServiceResponse<string>> DeleteUserDepartmentById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.UserDepartmentRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Department deleted successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetAllUserDepartments")]
        public async Task<ServiceResponse<List<UserDepartment>>> GetAllUserDepartments()
        {
            ServiceResponse<List<UserDepartment>> response = new ServiceResponse<List<UserDepartment>>();
            try
            {
                var list =await _unitOfWork.UserDepartmentRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.ToList();
                    response.Success = true;
                    response.Message = "User department List.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion

        #region User Designation
        [HttpPost("SaveUserDesignation")]
        public async Task<ServiceResponse<string>> SaveUserDesignation(UserDesignation req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req.Name.Any())
                {
                    var result = await _unitOfWork.UserDesignationRepository.Add(req);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "New designation added successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpPut("UpdateUserDesignation")]
        public async Task<ServiceResponse<string>> UpdateUserDesignation(UserDesignation req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req != null)
                {
                    var department =await _unitOfWork.UserDesignationRepository.GetById(req.Id);
                    department.Name = req.Name;
                    var result = await _unitOfWork.UserDesignationRepository.Update(department);
                    response.Message = "Record not updated";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Designation updated successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteUserDesignationById")]
        public async Task<ServiceResponse<string>> DeleteUserDesignationById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.UserDesignationRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Designation deleted successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetAllUserDesignations")]
        public async Task<ServiceResponse<List<UserDesignation>>> GetAllUserDesignations()
        {
            ServiceResponse<List<UserDesignation>> response = new ServiceResponse<List<UserDesignation>>();
            try
            {
                var list =await _unitOfWork.UserDesignationRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.ToList();
                    response.Success = true;
                    response.Message = "User designation List.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion

        #region User Group 
        [HttpPost("SaveUserGroup")]
        public async Task<ServiceResponse<string>> SaveUserGroup(UserGroup req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req.Name.Any())
                {
                    var result = await _unitOfWork.UserGroupRepository.Add(req);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "New group added successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpPut("UpdateUserGroup")]
        public async Task<ServiceResponse<string>> UpdateUserGroup(UserGroup req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req != null)
                {
                    var department =await _unitOfWork.UserGroupRepository.GetById(req.Id);
                    department.Name = req.Name;
                    var result = await _unitOfWork.UserGroupRepository.Update(department);
                    response.Message = "Record not updated";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Group updated successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteUserGroupById")]
        public async Task<ServiceResponse<string>> DeleteUserGroupById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.UserGroupRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Group deleted successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetAllUserGroups")]
        public async Task<ServiceResponse<List<UserGroup>>> GetAllUserGroups()
        {
            ServiceResponse<List<UserGroup>> response = new ServiceResponse<List<UserGroup>>();
            try
            {
                var list =await _unitOfWork.UserGroupRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.ToList();
                    response.Success = true;
                    response.Message = "User group List.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion

        #region Import Users
        [HttpPost("ImportUsersByAdmin")]
        public async Task<ActionResult<ServiceResponse<string>>> ImportUsersByAdmin([FromBody] ImportUserDTO data)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            List<string> userEmails = new();
            int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            response.Message = "Users are not imported in system.";
            try
            {
                if (data != null)
                {

                    if (data.Emails.Any())
                    {
                        string emails = data.Emails.Replace(";", ",").Replace(" ", ",").Replace("\n", ",");
                        var emailsList = emails.Split(',');
                        foreach (var email in emailsList)
                        {
                            userEmails.Add(email);

                        }
                    }
                    else if (data.CSVFILE.Any())
                    {
                        var fileLines = data.CSVFILE.Split(',');
                        foreach (var email in fileLines)
                        {
                            bool isEmail = Regex.IsMatch(email, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                            if (isEmail)
                            {
                                userEmails.Add(email);
                            }
                        }
                    }
                    if (userEmails != null && userEmails.Count > 0)
                    {
                        foreach (var email in userEmails)
                        {
                            AdminUser user = new()
                            {
                                Email = email,
                                AdminId = userId
                            };
                            var result = await _unitOfWork.AdminUserRepository.Add(user);
                            if (result.Success)
                            {
                                response.Success = true;
                                response.Message = "Users successfully updated in system.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Success = false;
                response.Message = "Error! Something went wrong.";
            }

            return response;
        }
        #endregion

        #region Notifications
        #region Notification Type
        [HttpPost("SaveNotificationType")]
        public async Task<ServiceResponse<string>> SaveNotificationType(NotificationType req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req != null)
                {
                    NotificationType category = new NotificationType() { Name = req.Name };
                    var result = await _unitOfWork.NotifyTypeRepository.Add(req);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Notification type added successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpPut("UpdateNotificationType")]
        public async Task<ServiceResponse<string>> UpdateNotificationType(NotificationType req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req != null)
                {
                    var obj =await _unitOfWork.NotifyTypeRepository.GetFirst(x => x.Id == req.Id);
                    obj.Name = req.Name;
                    var result = await _unitOfWork.NotifyTypeRepository.Update(obj);
                    response.Message = "Record not updated";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Notification type updated successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteNotificationTypeById")]
        public async Task<ServiceResponse<string>> DeleteNotificationTypeById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.NotifyTypeRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Notification type deleted successfully";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetAllNotificationTypesList")]
        public async Task<ServiceResponse<List<NotificationType>>> GetAllNotificationTypesList()
        {
            ServiceResponse<List<NotificationType>> response = new ServiceResponse<List<NotificationType>>();
            try
            {
                var list =await _unitOfWork.NotifyTypeRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.ToList();
                    response.Success = true;
                    response.Message = "Notification type List.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion

        #region Save Admin Notification
        [HttpPost("SaveAdminNotification")]
        public async Task<ServiceResponse<long>> SaveAdminNotification(AdminNotifyDTO req)
        {
            ServiceResponse<long> response = new ServiceResponse<long>();
            try
            {
                if (req != null)
                {
                    string imageTag = !string.IsNullOrEmpty(req.LogoUrl) ? Template.LogoImageTag.Replace("{logoUrl}", req.LogoUrl) : Template.LogoImageTag.Replace("{logoUrl}", Template.Learn2DefendLogo);
                    AdminNotification data = new AdminNotification()
                    {
                        NotifyTemplateString = req.NotifyTemplateString,
                        LogoUrl = req.LogoUrl,
                        NotifyTypeId = req.NotifyTypeId,
                        UniqueId = req.UniqueId,
                    };
                    var result = await _unitOfWork.AdminNotificationRepository.Add(data);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Notification added successfully";
                        response.Data = result.Data.Id;
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion
        #endregion
        #region User Dashboard Analytics
        [HttpGet("GetUserDashboardDataById")]
        public async Task<ServiceResponse<UserDashboardVM>> GetUserDashboardDataById(long Id)
        {
            ServiceResponse<UserDashboardVM> response = new ServiceResponse<UserDashboardVM>();
            response.Data = new();
            try
            {
                if (Id != 0)
                {
                    var quizRecords = await _unitOfWork.QuizRecordRepository.GetAll(x => x.EmployeeId == Id);
                    var trainingRecords = await _unitOfWork.TrainingRecordRepository.GetAll(x => x.EmployeeId == Id);
                    var phishingRecords = await _unitOfWork.PhishingRecordRepository.GetAll(x => x.EmployeeId == Id);
                    TimeSpan totalVideosTime = new TimeSpan();
                    TimeSpan totalWatchedTime = new TimeSpan();
                    double totalMarks = default;
                    double totalObtain = default;
                    double total = default;
                    double clicked = default;
                    if (phishingRecords != null && phishingRecords.Any())
                    {
                         total = phishingRecords.Count();
                         clicked = phishingRecords.Count(x => x.IsClick);
                        response.Data.PhishingPerformance = new()
                        {
                            PronePercentage = Math.Round((clicked / total) * 100),
                            EmailsDeliverd = (int)total,
                            Failuers = (int)clicked
                        };
                    }
                    if (trainingRecords != null && trainingRecords.Any())
                    {
                        trainingRecords.ToList().ForEach(x =>
                        {
                            totalVideosTime.Add(TimeSpan.Parse(x.CourseVideoTime));
                            totalWatchedTime.Add(TimeSpan.Parse(x.WatchedTime));
                        });
                        response.Data.TrainingAssignment = new()
                        {
                            CompletionPercentage = Math.Round((totalWatchedTime.TotalSeconds / totalVideosTime.TotalSeconds) * 100),
                            Completed = trainingRecords.Count(x => x.IsWatched),
                            InProgress = trainingRecords.Count(x => x.IsWatched == false),
                            NoStarted = trainingRecords.Count(x => x.IsWatched == false)
                        };
                    }
                    if (quizRecords != null && quizRecords.Any())
                    {
                        quizRecords.ToList().ForEach(x => {
                            totalMarks += x.TotalScore;
                            totalObtain += x.ObtainScore;
                        });
                        response.Data.RiskFactor = new()
                        {
                            Training = Math.Round(((totalWatchedTime.TotalSeconds/ totalVideosTime.TotalSeconds ) * 100) - 100),
                            Quiz = Math.Round(((totalObtain/ totalMarks) * 100) - 100),
                            Phishing = Math.Round(((clicked / total) * 100) - 100)
                        };
                    }
                }
            }
            catch (Exception ex)
            {

                response.Exception = ex.Message;
            }
            return response;
        }
        #endregion
    }
}
