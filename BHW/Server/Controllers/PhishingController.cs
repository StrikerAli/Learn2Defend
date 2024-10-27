using AutoMapper;
using BHW.Client.Pages.Phishing;
using BHW.Common.AdminModels;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.CommonDTO;
using BHW.Common.DTO.DashboardDTO;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.PostMarkDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.Enum;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Common.StaticFunctions;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Data.Migrations;
using BHW.QueryResource.APIUrls;
using BHW.QueryResource.Common;
using BHW.Server.Utility;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using System;
using System.Linq.Dynamic.Core;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text.RegularExpressions;
using VimeoDotNet.Models;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;
using Template = BHW.QueryResource.Common.Templates;

namespace BHW.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PhishingController : ControllerBase
    {
        private readonly ILogger<QuizController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IRecurringJobManager _recurringJobManager;
        private readonly HangfireServices _hangfireServices;
        private readonly string rootDirectory;
        private static string templateString = string.Empty;
        private static string logo = string.Empty;
        public PhishingController(
            IUnitOfWork unitOfWork,
            ILogger<QuizController> logger,
            IConfiguration config,
            IMapper mapper,
            IBackgroundJobClient backgroundJobClient,
            IRecurringJobManager recurringJobManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _config = config;
            _mapper = mapper;
            _backgroundJobClient = backgroundJobClient;
            _recurringJobManager = recurringJobManager;
            rootDirectory = @"C:\Learn2DefendData\";
            _hangfireServices = new HangfireServices(_backgroundJobClient, _recurringJobManager, _unitOfWork, _config);
        }
        #region Phishing Category

        [HttpPost("SavePhishingCategory")]
        public async Task<ServiceResponse<string>> SavePhishingCategory(PhishingCategoryDTO categoryDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (categoryDTO != null)
                {
                    PhishingCategory category = new PhishingCategory() { Title = categoryDTO.Title };
                    var result = await _unitOfWork.PhishingCategoryRepository.Add(category);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Phishing category added successfully";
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
        [HttpPut("UpdatePhishingCategory")]
        public async Task<ServiceResponse<string>> UpdatePhishingCategory(PhishingCategoryDTO categoryDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (categoryDTO != null)
                {
                    var categoryData = await _unitOfWork.PhishingCategoryRepository.GetFirst(x => x.Id == categoryDTO.Id);
                    categoryData.Title = categoryDTO.Title;
                    var result = await _unitOfWork.PhishingCategoryRepository.Update(categoryData);
                    response.Message = "Record not updated";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Phishing category updated successfully";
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
        [HttpDelete("DeletePhishingCategoryById")]
        public async Task<ServiceResponse<string>> DeletePhishingCategoryById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.PhishingCategoryRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Phishing category deleted successfully";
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
        [HttpGet("GetAllPhishingCategoriesList")]
        public async Task<ServiceResponse<List<PhishingCategoryDTO>>> GetAllPhishingCategoriesList()
        {
            ServiceResponse<List<PhishingCategoryDTO>> response = new ServiceResponse<List<PhishingCategoryDTO>>();
            try
            {
                var list = await _unitOfWork.PhishingCategoryRepository.GetAll();
                var categoryList = list.ToList();
                response.Message = "Record not found";
                if (categoryList.Count() > 0)
                {
                    response.Data = categoryList.Select(x => new PhishingCategoryDTO()
                    {
                        Id = (int)x.Id,
                        Title = x.Title,
                    }).ToList();
                    response.Success = true;
                    response.Message = "Phishing Category List.";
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
        #region Email Templates
        [HttpPost("SaveEmailTemplateCategory")]
        public async Task<ServiceResponse<string>> SaveEmailTemplateCategory(EmailTemplateDTO templateDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (templateDTO != null)
                {
                    EmailTemplate template = new EmailTemplate()
                    {
                        Title = templateDTO.Title,
                        CategoryId = (int)templateDTO.CategoryId,
                        TemplateString = templateDTO.TemplateString,
                        Subject = templateDTO.Subject,
                        TemplateTypeId = templateDTO.TemplateTypeId
                    };
                    var result = await _unitOfWork.EmailTemplateRepository.Add(template);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Email template added successfully";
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

        [HttpPut("UpdateEmailTemplate")]
        public async Task<ServiceResponse<string>> UpdateEmailTemplate(EmailTemplateDTO templateDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (templateDTO != null)
                {
                    var templateData = await _unitOfWork.EmailTemplateRepository.GetFirst(x => x.Id == templateDTO.Id);
                    templateData.Title = templateDTO.Title;
                    templateData.CategoryId = (int)templateDTO.CategoryId;
                    templateData.Subject = templateDTO.Subject;
                    var result = await _unitOfWork.EmailTemplateRepository.Update(templateData);
                    response.Message = "Record not updated";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Email template updated successfully";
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

        [HttpDelete("DeleteEmailTemplateById")]
        public async Task<ServiceResponse<string>> DeleteEmailTemplateById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            var date = DateTime.UtcNow;
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.EmailTemplateRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Email template deleted successfully";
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

        [HttpGet("GetAllEmailTemplateList")]
        public async Task<ServiceResponse<List<EmailTemplateDTO>>> GetAllEmailTemplateList()
        {
            ServiceResponse<List<EmailTemplateDTO>> response = new ServiceResponse<List<EmailTemplateDTO>>();
            try
            {
                var categories = await _unitOfWork.PhishingCategoryRepository.GetAll();
                var categoryList = categories.OrderByDescending(x => x.DateCreated).ToList();
                var result = await _unitOfWork.EmailTemplateRepository.GetAll(x => x.TemplateTypeId == (int)TemplateType.PhishingTemplate && x.IsDeleted == false);
                var emailList = result.OrderByDescending(x => x.DateCreated).ToList();
                response.Message = "Record not found";
                if (emailList.Count() > 0)
                {
                    response.Data = (from t in emailList
                                     join c in categoryList
                                     on t.CategoryId equals c.Id
                                     select new EmailTemplateDTO
                                     {
                                         Id = t.Id,
                                         Title = t.Title,
                                         Subject = t.Subject,
                                         TemplateString = t.TemplateString,
                                         CategoryId = t.CategoryId,
                                         CategoryName = c.Title,
                                         TemplateTypeId = t.TemplateTypeId
                                     }).ToList();
                    response.Success = true;
                    response.Message = " List of Email Templates";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpGet("GetAllNotificationTemplateList")]
        public async Task<ServiceResponse<List<EmailTemplateDTO>>> GetAllNotificationTemplateList()
        {
            ServiceResponse<List<EmailTemplateDTO>> response = new ServiceResponse<List<EmailTemplateDTO>>();
            try
            {
                var categories = await _unitOfWork.NotifyTypeRepository.GetAll();
                var result = await _unitOfWork.EmailTemplateRepository.GetAll(x => x.TemplateTypeId == (int)TemplateType.NotifyTemplate && x.IsDeleted == false);
                var emailList = result.OrderByDescending(x => x.DateCreated).ToList();
                response.Message = "Record not found";
                if (emailList.Count() > 0)
                {
                    response.Data = (from t in emailList
                                     join c in categories
                                     on t.CategoryId equals c.Id
                                     select new EmailTemplateDTO
                                     {
                                         Id = t.Id,
                                         Title = t.Title,
                                         Subject = t.Subject,
                                         TemplateString = t.TemplateString,
                                         CategoryId = t.CategoryId,
                                         CategoryName = c.Name,
                                         TemplateTypeId = t.TemplateTypeId
                                     }).ToList();
                    response.Success = true;
                    response.Message = " List of Notification Templates";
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

        #region Admin Phishing 
        [HttpGet("GetAllEmailTemplatesByCategoryId")]
        public async Task<ServiceResponse<List<EmailTemplateDTO>>> GetAllEmailTemplatesByCategoryId(int id)
        {
            ServiceResponse<List<EmailTemplateDTO>> response = new ServiceResponse<List<EmailTemplateDTO>>();
            try
            {
                var categories = await _unitOfWork.PhishingCategoryRepository.GetAll();
                var result = await _unitOfWork.EmailTemplateRepository.GetAll(x => x.CategoryId == id);
                response.Message = "Record not found";
                if (result.Count() > 0)
                {
                    response.Data = (from t in result
                                     join c in categories
                                     on t.CategoryId equals c.Id
                                     select new EmailTemplateDTO
                                     {
                                         Id = t.Id,
                                         Title = t.Title,
                                         TemplateString = t.TemplateString,
                                         CategoryId = t.CategoryId,
                                         CategoryName = c.Title
                                     }).ToList();
                    response.Success = true;
                    response.Message = " List of Email Templates";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpGet("GetAllEmailTemplatesByNotifyTypeId")]
        public async Task<ServiceResponse<List<EmailTemplateDTO>>> GetAllEmailTemplatesByNotifyTypeId(int id)
        {
            ServiceResponse<List<EmailTemplateDTO>> response = new ServiceResponse<List<EmailTemplateDTO>>();
            try
            {
                var categories = await _unitOfWork.NotifyTypeRepository.GetAll();
                var result = await _unitOfWork.EmailTemplateRepository.GetAll(x => x.CategoryId == id);
                response.Message = "Record not found";
                if (result.Count() > 0)
                {
                    response.Data = (from t in result
                                     join c in categories
                                     on t.CategoryId equals c.Id
                                     select new EmailTemplateDTO
                                     {
                                         Id = t.Id,
                                         Title = t.Title,
                                         TemplateString = t.TemplateString,
                                         CategoryId = t.CategoryId,
                                         CategoryName = c.Name
                                     }).ToList();
                    response.Success = true;
                    response.Message = " List of Email Templates";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost("SaveAdminPhishing")]
        public async Task<ServiceResponse<List<DeliveryStatus>>> SaveAdminPhishing(AdminPhishingDTO data)
        {
            ServiceResponse<List<DeliveryStatus>> response = new ServiceResponse<List<DeliveryStatus>>();
            EmailTemplate template = new EmailTemplate();
            List<string> userEmails = new();
            List<UserEmailDTO> userEmailList = new();
            List<DeliveryStatus> deliveryStatuses = new();
            List<PhishingRecord> phishingRecordList = new();
            int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
            Guid guid = Guid.NewGuid();
            string quizLink = string.Empty;
            try
            {
                if (data != null)
                {
                    AdminPhishing obj = new AdminPhishing()
                    {
                        PhishingUniqueId = guid.ToString(),
                        AdminUserID = userId,
                        CategoryId = data.CategoryId,
                        ExpiryDate = data.ExpiryDate,
                        TemplateId = data.TemplateId,
                        Random = data.Random,
                        DomainId = data.DomainId,
                        RootDomainId = data.RootDomainId,
                        StartDate = data.StartDate,
                        AllowSubmission = data.AllowSubmission,
                        IsSchedule = data.IsSchedule
                    };
                    //Create phishing link
                    var domain = await _unitOfWork.PhishingDomainRepository.GetById(data.DomainId);
                    var rootDomain = await _unitOfWork.RootDomainRepository.GetById(data.RootDomainId);
                    //  quizLink = domain.DomainLink +"/"+rootDomain.RootName +"/" + guid.ToString() + "/";
                    quizLink = APIURL.BaseUrl + "service" + "/" + guid.ToString() + "/";
                    string link = quizLink;
                    //Save admin setup course in Database
                    var result = await _unitOfWork.AdminPhishingRepository.Add(obj);
                    var phishingCategory = await _unitOfWork.PhishingCategoryRepository.GetById(data.CategoryId);
                    // Setup Background job
                    if (data.IsSchedule)
                    {
                        BHW.Data.Infrastructure.Entities.BackgroundJob job = new()
                        {
                            UserId = userId,
                            ModuleType = Convert.ToInt32(ModuleType.PhishingModule),
                            CampaignUniqueId = obj.PhishingUniqueId,
                            StartDate = Convert.ToDateTime(data.StartDate),
                            IsSend = false
                        };
                        var background = await _unitOfWork.BackgroundJobRepository.Add(job);
                        response.Message = "Phishing campaign has been schedule.";
                        response.Success = true;
                    }
                    // Schedule Admin Notification
                    if (data.AdminNotifyId != 0)
                    {
                        var adminNotifyList = await _unitOfWork.AdminNotificationRepository.GetAll(x => x.UniqueId == data.AdminNotifyId);
                        foreach (var item in adminNotifyList.ToList())
                        {
                            logo = item.LogoUrl;
                            templateString = item.NotifyTemplateString;
                            item.AdminId = userId;
                            item.EndDate = (DateTime)data.ExpiryDate;
                            item.CampaignName = "Phishing Campaign";
                            item.CampaignType = (int)ModuleType.PhishingModule;
                            item.CampaignUniqueId = obj.PhishingUniqueId;
                            var adminResult = await _unitOfWork.AdminNotificationRepository.Update(item);
                        }
                    }
                    if (data.Random)
                    {
                        var templateList = await _unitOfWork.EmailTemplateRepository.GetAll();
                        Random ran = new Random();
                        int randomIndex = ran.Next(0, templateList.ToList().Count());
                        template = templateList.ToList()[randomIndex];
                    }
                    else
                    {
                        template = await _unitOfWork.EmailTemplateRepository.GetFirst(x => x.CategoryId == data.CategoryId);
                    }
                    //send Emails To Employees
                    if (result.Success && data.Emails.Any())
                    {
                        string emails = data.Emails.Replace(";", "!").Replace(" ", "!").Replace("\n", "!");
                        var emailsList = emails.Split('!');
                        foreach (var email in emailsList)
                        {
                            if (!string.IsNullOrEmpty(email))
                            {
                                userEmails.Add(email);
                            }
                        }
                    }
                    else if (result.Success && data.CSVFILE.Any())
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
                    else if (data.AllUsers)
                    {
                        var users = await _unitOfWork.AdminUserRepository.GetAll();
                        var userList = users.ToList();
                        if (userList != null && userList.Count > 0)
                        {
                            userList.ForEach(x => userEmails.Add(x.Email));
                        }
                    }
                    else if (data.Groups != null && data.Groups.Count > 0)
                    {
                        foreach (var item in data.Groups)
                        {
                            var users = await _unitOfWork.AdminUserRepository.GetAll(x => x.GroupId == item);
                            var userList = users.ToList();
                            if (userList != null && userList.Count > 0)
                            {
                                userList.ForEach(x => userEmails.Add(x.Email));
                            }
                        }
                    }
                    if (userEmails != null && userEmails.Count > 0)
                    {
                        foreach (var email in userEmails)
                        {
                            string linkUrl = string.Empty;
                            Guid uid = Guid.NewGuid();
                            linkUrl = link + uid.ToString();
                            string anchorTag = "<a href=" + linkUrl + " style='text-decoration:none;'>click here</a>";
                            string templateEmail = string.Empty;
                            templateEmail = !string.IsNullOrEmpty(templateString) ? Template.SampleTemplate.Replace("{Body}", templateString) : Template.DefaultTemplate;
                            var user = await _unitOfWork.AdminUserRepository.GetFirst(x => x.Email == email);
                            templateEmail = user != null ? templateEmail.Replace("{First_Name}", user.FirstName) : templateEmail.Replace("{First_Name}", " ");
                            templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN}", phishingCategory.Title);
                            templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN_END_AT}", data.ExpiryDate.ToString());
                            templateEmail = templateEmail.Replace("{LOGIN_LINK}", Template.LinkAnchorTag);
                            templateEmail = templateEmail.Replace("{LINK}", linkUrl);
                            templateEmail = templateEmail.Replace("{Logo}", logo);

                            //Add new User
                            int Id = default;
                            var userData = await _unitOfWork.AdminUserRepository.GetFirst(x => x.Email == email);
                            if (userData != null && !string.IsNullOrEmpty(userData.Email))
                            {
                                Id = (int)userData.Id;
                            }
                            else
                            {
                                AdminUser adminUser = new()
                                {
                                    Email = email,
                                };
                                var responseData = await _unitOfWork.AdminUserRepository.Add(adminUser);
                                Id = (int)responseData.Data.Id;
                            }
                            PhishingRecord employee = new PhishingRecord()
                            {
                                EmployeeId = Id,
                                EmployeeEmail = email,
                                AdminId = userId,
                                UserUniqueId = uid.ToString(),
                                PhishingUniqueId = obj.PhishingUniqueId,
                                Link = anchorTag,
                                EmailTemplate = templateString,
                            };
                            phishingRecordList.Add(employee);
                            UserActiveCampaign activeCampaign = new()
                            {
                                UserEmail = email,
                                CampaignType = (int)ModuleType.PhishingModule,
                                AssignmentName = phishingCategory.Title,
                            };
                            var activeResult = await _unitOfWork.UserActiveCampaignRepository.Add(activeCampaign);

                            template.TemplateString = template.TemplateString.Replace("{Link}", anchorTag);

                            UserEmailDTO emailDTO = new() { Email = email, TemplateString = templateEmail };
                            userEmailList.Add(emailDTO);
                            response.Message = "Phishing link has been sent.";
                            response.Success = true;

                        }
                        if (userEmailList.Any() && !data.IsSchedule)
                        {
                            var emailResponse = await EmailServices.SendBulkEmailsByPostmark(_config, userEmailList, "Phishing Link");

                            for (int i = 0; i < emailResponse.Count; i++)
                            {
                                DeliveryStatus deliveryStatus = new()
                                {
                                    Subject = "Phishing Link",
                                    MessageId = emailResponse[i].MessageID,
                                    SentAt = DateTime.UtcNow.ToString(),
                                    Status = emailResponse[i].Message,
                                    CampaignId = obj.PhishingUniqueId,
                                    Email = userEmailList[i].Email
                                };
                                if (string.IsNullOrEmpty(emailResponse[i].To))
                                {
                                    phishingRecordList.FirstOrDefault(x => x.EmployeeEmail == userEmailList[i].Email).IsDeliverd = false;
                                    phishingRecordList.FirstOrDefault(x => x.EmployeeEmail == userEmailList[i].Email).MessageId = emailResponse[i].MessageID;
                                }
                                deliveryStatuses.Add(deliveryStatus);
                            }
                            var emp = await _unitOfWork.PhishingRecordRepository.AddMultiple(phishingRecordList);
                            var delivery = await _unitOfWork.EmailDeliveryStatusRepository.AddMultiple(deliveryStatuses);
                            if (delivery.Success)
                            {
                                response.Data = deliveryStatuses;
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

        [HttpGet("GetAdminPhishingCampaignList")]
        public async Task<ServiceResponse<List<AdminPhishingDTO>>> GetAdminPhishingCampaignList()
        {
            ServiceResponse<List<AdminPhishingDTO>> response = new ServiceResponse<List<AdminPhishingDTO>>();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var categories = await _unitOfWork.PhishingCategoryRepository.GetAll();
                var templates = await _unitOfWork.EmailTemplateRepository.GetAll();
                var result = await _unitOfWork.AdminPhishingRepository.GetAll(x => x.AdminUserID == userId);
                var adminList = result.OrderByDescending(x => x.DateCreated).ToList();
                response.Message = "Record not found";
                if (adminList.Count() > 0)
                {
                    response.Data = (from t in adminList
                                     join c in categories
                                     on t.CategoryId equals c.Id
                                     join e in templates
                                     on t.TemplateId equals e.Id
                                     select new AdminPhishingDTO
                                     {
                                         Id = t.Id,
                                         PhishingUniqueId = t.PhishingUniqueId,
                                         CategoryName = c.Title,
                                         TemplateTitle = e.Title,
                                         Random = t.Random,
                                         ExpiryDate = t.ExpiryDate,
                                         IsSchedule = t.IsSchedule
                                     }).ToList();
                    response.Success = true;
                    response.Message = " List of admin phishing campaigns";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpDelete("DeleteAdminPhishingCampaignById")]
        public async Task<ServiceResponse<string>> DeleteAdminPhishingCampaignById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.AdminPhishingRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Email template deleted successfully";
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

        #region User Phishing Link Tracking
        [HttpGet("TrackUserPhishingClick")]
        [AllowAnonymous]
        public async Task<ServiceResponse<string>> TrackUserPhishingClick(string phishingId, string userId,string browser = null)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (phishingId.Any() && userId.Any())
                {
                    var userRecord = await _unitOfWork.UserPhishingReportRepository.GetFirst(x => x.UserRowId.Equals(userId) && x.CampaignId.Equals(phishingId));
                    if (userRecord != null)
                    {
                        userRecord.Click = true;
                        userRecord.Browser = browser;
                        var result = await _unitOfWork.UserPhishingReportRepository.Update(userRecord);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return response;
        }
        #endregion

        #region Phishing Domain
        [HttpPost("SavePhishingDomain")]
        public async Task<ServiceResponse<string>> SavePhishingDomain(PhishingDomainDTO domainDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (domainDTO != null)
                {
                    PhishingDomain domain = new PhishingDomain() { DomainLink = domainDTO.DomainLink };
                    var result = await _unitOfWork.PhishingDomainRepository.Add(domain);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Phishing domain added successfully";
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

        [HttpPut("UpdatePhishingDomain")]
        public async Task<ServiceResponse<string>> UpdatePhishingDomain(PhishingDomainDTO domainDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (domainDTO != null)
                {
                    var domain = await _unitOfWork.PhishingDomainRepository.GetFirst(x => x.Id == domainDTO.Id);
                    domain.DomainLink = domainDTO.DomainLink;
                    var result = await _unitOfWork.PhishingDomainRepository.Update(domain);
                    response.Message = "Record not updated";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Phishing domain updated successfully";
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

        [HttpDelete("DeletePhishingDomainById")]
        public async Task<ServiceResponse<string>> DeletePhishingDomainById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.PhishingDomainRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Phishing domain deleted successfully";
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

        [HttpGet("GetAllPhishingDomainList")]
        public async Task<ServiceResponse<List<PhishingDomainDTO>>> GetAllPhishingDomainList()
        {
            ServiceResponse<List<PhishingDomainDTO>> response = new ServiceResponse<List<PhishingDomainDTO>>();
            try
            {
                var list = await _unitOfWork.PhishingDomainRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.Select(x => new PhishingDomainDTO()
                    {
                        Id = (int)x.Id,
                        DomainLink = x.DomainLink,
                    }).ToList();
                    response.Success = true;
                    response.Message = "Phishing domain List.";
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

        #region Root Domain
        [HttpPost("SaveRootDomain")]
        public async Task<ServiceResponse<string>> SaveRootDomain(RootDomainDTO domainDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (domainDTO != null)
                {
                    RootDomain domain = new RootDomain()
                    {

                        RootName = domainDTO.PageName,
                        RootType = domainDTO.PageType,
                        RootTypeName = domainDTO.PageTypeName,
                        DomainId = domainDTO.DomainId
                    };
                    var result = await _unitOfWork.RootDomainRepository.Add(domain);
                    response.Message = "Record not added";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Landing domain added successfully";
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

        [HttpPut("UpdateRootDomain")]
        public async Task<ServiceResponse<string>> UpdateRootDomain(RootDomainDTO domainDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (domainDTO != null)
                {
                    var domain = await _unitOfWork.RootDomainRepository.GetFirst(x => x.Id == domainDTO.Id);
                    domain.RootName = domainDTO.PageName;
                    domain.RootType = domainDTO.PageType;
                    domain.RootTypeName = domainDTO.PageTypeName;
                    domain.DomainId = domainDTO.DomainId;
                    var result = await _unitOfWork.RootDomainRepository.Update(domain);
                    response.Message = "Record not updated";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Landing domain updated successfully";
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

        [HttpDelete("DeleteRootDomainById")]
        public async Task<ServiceResponse<string>> DeleteRootDomainById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (Id != 0)
                {
                    var result = await _unitOfWork.RootDomainRepository.Delete((long)Id);
                    response.Message = "Record not deleted";
                    if (result != null && result.Success)
                    {
                        response.Success = true;
                        response.Message = "Phishing domain deleted successfully";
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

        [HttpGet("GetAllRootDomainList")]
        public async Task<ServiceResponse<List<RootDomainDTO>>> GetAllRootDomainList()
        {
            ServiceResponse<List<RootDomainDTO>> response = new ServiceResponse<List<RootDomainDTO>>();
            try
            {
                var list = await _unitOfWork.RootDomainRepository.GetAll();
                var domains = await _unitOfWork.PhishingDomainRepository.GetAll();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = (from root in list
                                     join domain in domains on
                                     root.DomainId equals domain.Id
                                     select new RootDomainDTO
                                     {
                                         Id = (int)root.Id,
                                         PageName = root.RootName,
                                         PageType = root.RootType,
                                         PageTypeName = root.RootTypeName,
                                         DomainId = root.DomainId,
                                         DomainLink = domain.DomainLink
                                     }).ToList();
                    response.Success = true;
                    response.Message = "Phishing domain List.";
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
        #region Phishing Analytics
        [HttpGet("GetPhishingAnalyticsById")]
        public async Task<ServiceResponse<PhishingAnalyticsData>> GetPhishingAnalyticsById(string id)
        {
            ServiceResponse<PhishingAnalyticsData> response = new ServiceResponse<PhishingAnalyticsData>();
            try
            {
                var quiz = await _unitOfWork.AdminPhishingRepository.GetFirst(x => x.PhishingUniqueId == id);
                var users = await _unitOfWork.PhishingRecordRepository.GetAll(x => x.PhishingUniqueId == id);
                var adminNotifications = await _unitOfWork.AdminNotificationRepository.GetAll(x => x.CampaignUniqueId == id);
                var notifyTypes = await _unitOfWork.NotifyTypeRepository.GetAll();
                response.Message = "Campagn Analytics not found.";
                if (quiz != null)
                {
                    var notifyScheduleList = (from x in adminNotifications
                                              join y in notifyTypes
                                              on x.NotifyTypeId equals y.Id
                                              select new NotifyScheduleModel
                                              {
                                                  NotifyTypeName = y.Name,
                                                  StartDate = x.DateCreated.ToString(),
                                                  EndDate = x.EndDate.ToString()
                                              }).ToList();
                    response.Data = new PhishingAnalyticsData()
                    {
                        StartDate = quiz.StartDate.ToString(),
                        EndDate = quiz.ExpiryDate.ToString(),
                        Enrolled = users.ToList().Count,
                        NotifyScheduleList = notifyScheduleList,
                        Failed = users.Count(x => x.IsClick == true),
                        PronePercentage = Math.Round(((double)users.Count(x => x.IsClick == true) / (double)users.ToList().Count) * 100, 2),
                        Status = DateTime.Now > Convert.ToDateTime(quiz.ExpiryDate) ? true : false
                    };
                    response.Success = true;
                    response.Message = "Campain Analytics Data.";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
            }

            return response;
        }
        #endregion
        #region Send Test Email to Admin User
        [HttpGet("SendPhishingEmailToAdmin")]
        public async Task<ServiceResponse<string>> SendPhishingEmailToAdmin(int Id)
        {
            ServiceResponse<string> response = new();
            var template = await _unitOfWork.EmailTemplateRepository.GetById(Id);
            if (template != null)
            {
                EmailServices.SendEmailByPostmark(_config, template.TemplateString, "thecodetime0101@gmail.com", "Phishing Test Email Template");
                response.Success = true;
                response.Message = "Test email has been sent.";
            }
            return response;
        }
        #endregion
        #region Phishing version 2
        [HttpGet("GetPhishingRiskHistory")]
        public async Task<ServiceResponse<RiskHistoryDTO>> GetPhishingRiskHistory()
        {
            ServiceResponse<RiskHistoryDTO> response = new();
            try
            {
                response.Data = new();
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var phishingCampaigns = await _unitOfWork.PhishingCampaignRepository.GetAll(x => x.AdminId == userId && x.IsDeleted == false);
                var phishingRecords = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.IsDeleted == false);
                for (int i = 5; i >= 1; i--)
                {
                    List<decimal> currentRisks = new();
                    DateTime monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    DateTime startDate = monthStart.AddMonths(-i);
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1);
                    response.Data.Dates.Add(startDate.ToString("MMM-yy"));
                    var currentPhishingRecords = (from p in phishingCampaigns
                                                  join r in phishingRecords
                                                  on p.RowId.ToString() equals r.CampaignId
                                                  where p.DateCreated >= startDate && p.DateCreated <= endDate
                                                  select new { r }).ToList();
                    currentRisks.Add(StaticFunctions.CalculatePhishingRisk(currentPhishingRecords.Count(), currentPhishingRecords.Count(x => x.r.Click)));
                    response.Data.Data.Add((int)currentRisks.CalcualteOverallRisk());
                }
               // response.Data.Data.Add(100);
            }
            catch (Exception ex)
            {

            }
            return response;
        }
        [HttpPost("CreatePhishingCampaignV2")]
        public async Task<ServiceResponse<string>> CreatePhishingCampaignV2(PhishingCampaignDTO data)
        {
            ServiceResponse<string> response = new();
            PhishingCampaign campaign = new();
            List<UserPhishingReport> userReports = new();
            List<AdminUser> batchUsers = new();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                if (data is not null)
                {
                    data.AdminId = userId;
                    data.Status = CampaignStatus.Active;
                    _mapper.Map(data, campaign);
                    var result = await _unitOfWork.PhishingCampaignRepository.Add(campaign);
                    if (result.Success)
                    {
                        List<int> groupsIds = new List<int>(Array.ConvertAll(campaign.GroupIdList.Split(','), int.Parse));
                        var adminUsers = await _unitOfWork.AdminUserRepository.GetAll(x => x.AdminId == userId);
                        var users = groupsIds.Contains(0) ? adminUsers.ToList() : adminUsers.Where(obj => groupsIds.Contains(obj.GroupId)).ToList();
                        var phishingCategories = await _unitOfWork.PhishingCategoryRepository.GetAll();
                        // Get phishing categories name
                        List<int> categoryIds = new List<int>(Array.ConvertAll(campaign.CategoryIdList.Split(','), int.Parse));
                        var campaignCategories = phishingCategories.Where(obj => categoryIds.Contains((int)obj.Id)).Select(x => x.Title).ToList();
                        int groupCount = (int)Math.Ceiling((double)users.Count() / campaign.OverDays);
                        var usersGroups =data.IsSchedule? users.
                            Select((u, i) => new { User = u, GroupIndex = i / groupCount })
                            .GroupBy(x => x.GroupIndex)
                            //.Select(g => g.Select(y => y.User).ToList())
                            .ToList() : users.Select((u,i) => new {User = u, GroupIndex = 0}).GroupBy(x=> x.GroupIndex).ToList();
                        //Set different campaigns on the bases of overdays
                        for (int i = 0; i < usersGroups.Count; i++)
                        {
                             batchUsers = usersGroups[i].Select(x => x.User).ToList();
                            PhishingCampaignHistory history = new()
                            {
                                CampaignRowId = campaign.RowId.ToString(),
                                Subject = string.Join(",", campaignCategories),
                                StartedOn = campaign.StartDate.AddDays(i),
                                NumberOfUsers = batchUsers.Count,
                                Status = CampaignStatus.Active
                            };

                            // Save campaign in database
                            var historyCampaign = await _unitOfWork.PhishingHistoryRepository.Add(history);
                            batchUsers.ForEach(user =>
                            {
                                string link = APIURL.BaseUrl + "service" + "/" + result.Data.RowId.ToString() + "/" + user.RowId.ToString();
                                UserPhishingReport report = new()
                                {
                                    UserRowId = user.RowId.ToString(),
                                    FullName = user.FirstName + " " + user.LastName,
                                    Email = user.Email,
                                    CampaignId = campaign.RowId.ToString(),
                                    CampaignHistoryRowId = historyCampaign.Data.RowId.ToString(),
                                    AdminId = userId,
                                    AnchorLink = link
                                };
                                userReports.Add(report);
                            });
                        }
                        await _unitOfWork.UserPhishingReportRepository.AddMultiple(userReports);
                        switch (data.Frequency)
                        {
                            case CampaignFrequency.OneTime:
                                //send emails in overdays , the purpose of loop here is that it set campaign according to overdays and send emails in multiple days in batches
                                _hangfireServices.SchduleOneTimeCampaign((int)result.Data.Id, ModuleType.PhishingModule, data.StartDate, data.IsSchedule, data.BusinessDays, data.Frequency);
                                break;
                            case CampaignFrequency.BiWeekly:
                                _hangfireServices.ScheduleBiWeeklyJob((int)result.Data.Id, ModuleType.PhishingModule, data.StartDate);
                                break;
                            default:
                                _hangfireServices.ScheduleCampaign((int)result.Data.Id, ModuleType.PhishingModule, data.Frequency, data.StartDate, data.IsSchedule, data.BusinessDays);
                                break;
                        }
                        response.Success = true;
                        response.Message = "Campaign created successfully.";
                    }

                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Something went wrong while saving data.";
            }
            return response;
        }
        [HttpGet("GetAllPhishingCampaignsV2")]
        public async Task<ServiceResponse<List<PhishingCampaignTableDTO>>> GetAllPhishingcCampaignsV2()
        {
            ServiceResponse<List<PhishingCampaignTableDTO>> response = new();
            response.Data = new();
            List<PhishingCampaignTableDTO> campaignDTO = new();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var campaigns = await _unitOfWork.PhishingCampaignRepository.GetAll(x => x.AdminId == userId && x.IsDeleted == false);
                if (campaigns is not null && campaigns.Any())
                {
                    _mapper.Map(campaigns.OrderByDescending(x => x.Id), campaignDTO);
                    var groups = await _unitOfWork.UserGroupRepository.GetAll();
                    var phishingRecords = await _unitOfWork.PhishingRecordRepository.GetAll();
                    var phishingRecordsList = phishingRecords.ToList();
                    var groupDic = groups.ToDictionary(x=> x.Id.ToString(), x=> x.Name);
                    campaignDTO = campaignDTO.Select(campaign =>
                    {
                        // Extracting group names based on group IDs using LINQ
                        var groupIds = new HashSet<string>(campaign.GroupIdList.Split(','));
                        var groupNames = groupIds.Where(g => groupDic.ContainsKey(g))
                                                 .Select(g => groupDic[g]);

                        campaign.GroupIdList = string.Join(",", groupNames);

                        // Calculate Phishi-prone
                        var records = phishingRecordsList.Where(x => x.PhishingUniqueId.Equals(campaign.RowId.ToString())).ToList();
                        campaign.Phishprone = StaticFunctions.CalculatePhishingRisk(records.Count(), records.Count(x => x.IsClick));
                        campaign.Progress = (int)StaticFunctions.CalculatePhishingRisk(records.Count(), records.Count(x => x.IsDeliverd));

                        return campaign;
                    }).ToList();
                    response.Data.AddRange(campaignDTO.ToList());
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Something went wrong while fetching data.";
                response.Success = false;
            }
            return response;
        }
        [HttpGet("GetPhishingCampaignsProgress")]
        public async Task<ServiceResponse<CampaignsProgressDTO>> GetPhishingCampaignsProgress()
        {
            ServiceResponse<CampaignsProgressDTO> response = new();
            response.Data = new();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var campaigns = await _unitOfWork.PhishingCampaignRepository.GetAll(x => x.AdminId == userId && x.IsDeleted == false);
                response.Message = "Record not found.";
                if (campaigns is not null && campaigns.Any())
                {
                    int total = campaigns.Count(x => x.IsActive);
					response.Data = new()
                    {
                      Total = total == 0 ? 1 : total,
                      Complete = campaigns.Count(x => x.Status == CampaignStatus.Closed),
                      Inprgress = campaigns.Count(x => x.Status == CampaignStatus.Active),
                      Incomplete = 0
                    };
                    response.Success = true;
                    response.Message = "Campaigns progress";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Something went wrong while fetching data.";
                response.Success = false;
            }
            return response;
        }
        [HttpGet("GetPhishingReportsByCampaignId")]
        public async Task<ServiceResponse<List<UserPhishingReport>>> GetPhishingReportsByCampaignId(string Id)
        {
            ServiceResponse<List<UserPhishingReport>> response = new ServiceResponse<List<UserPhishingReport>>();
            try
            {
                var list = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignId == Id && x.Click && x.IsDeleted == false);
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.OrderByDescending(x => x.DateCreated).ToList();
                    response.Success = true;
                    response.Message = "Phishing record.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetPhishingHistoryByCampaignId")]
        public async Task<ServiceResponse<List<PhishingCampaignHistory>>> GetPhishingHistoryByCampaignId(string Id)
        {
            ServiceResponse<List<PhishingCampaignHistory>> response = new ServiceResponse<List<PhishingCampaignHistory>>();
            try
            {
                var list = await _unitOfWork.PhishingHistoryRepository.GetAll(x => x.CampaignRowId == Id && x.IsDeleted == false);
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.OrderByDescending(x => x.DateCreated).ToList();
                    response.Success = true;
                    response.Message = "Phishing record.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetPhishingCampaignDetailsById")]
        public async Task<ServiceResponse<PhishingCampaignReportDTO>> GetPhishingCampaignDetailsById(string Id)
        {
            ServiceResponse<PhishingCampaignReportDTO> response = new();
            response.Data = new();
            try
            {
                var campaign = await _unitOfWork.PhishingCampaignRepository.GetByRowId(Guid.Parse(Id)) ;
                var campaignReports = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignId == Id && x.IsDeleted == false);
                if (campaignReports is not null && campaignReports.Any())
                {
                    decimal phishProne = StaticFunctions.CalculatePhishingRisk(campaignReports.Count(), campaignReports.Count(x => x.Click));
                    response.Data = new()
                    {
                        Status = campaign.Status,
                        PhisProne = phishProne,
                        PhishGrowth = phishProne > 50 ? true : false,
                        StartDate = campaign.StartDate.ToString("yyyy-MM-dd"),
                        Enrolled = campaignReports.Count()
                    };
                    response.Success = true;
                    response.Message = "Phishing Campaign Single Details";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error! Something went wrong.";
                response.Exception = ex.Message;
            }
            return response;
        }
        [HttpGet("GetSinglePhishingCampaignGraphDataById")]
        public async Task<ServiceResponse<RiskHistoryDTO>> GetSinglePhishingCampaignGraphDataById(string Id)
        {
            ServiceResponse<RiskHistoryDTO> response = new();
            response.Data = new();
            try
            {
                var campaignHistory = await _unitOfWork.PhishingHistoryRepository.GetAll(x => x.CampaignRowId == Id &&  x.IsDeleted == false );
                var userReports = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignId == Id && x.IsDeleted == false);
                if (userReports is not null && userReports.Any())
                {
                    response.Data.Data.Add(0);
                    response.Data.Dates.Add(string.Empty);
                    foreach (var campaign in campaignHistory)
                    {
                        response.Data.Data.Add(StaticFunctions.CalculatePhishingRisk(userReports.Count(x => x.CampaignHistoryRowId == campaign.RowId.ToString()), userReports.Count(x => x.CampaignHistoryRowId == campaign.RowId.ToString() && x.Click)));
                        response.Data.Dates.Add(campaign.StartedOn.ToString("MM-dd-yyyy"));
                    }
                    response.Success = true;
                    response.Message = "Single campaign graph data.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Exception = ex.Message;
                response.Message = "Error! Something went wrong.";
            }
            return response;
        }
        [HttpGet("GetPhishingCampaignHistoryDetailsById")]
        public async Task<ServiceResponse<PhishingCampaignReportDTO>> GetPhishingCampaignHistoryDetailsById(string Id)
        {
            ServiceResponse<PhishingCampaignReportDTO> response = new();
            response.Data = new();
            try
            {
                var campaign = await _unitOfWork.PhishingHistoryRepository.GetFirst(x => x.RowId.ToString() == Id);
                var campaignReports = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == Id && x.IsDeleted == false);
                if (campaignReports is not null && campaignReports.Any())
                {
                    decimal phishProne = StaticFunctions.CalculatePhishingRisk(campaignReports.Count(), campaignReports.Count(x => x.Click));
                    response.Data = new()
                    {
                        Status = campaign.Status,
                        PhisProne = phishProne,
                        PhishGrowth = phishProne > 50 ? true : false,
                        StartDate = campaign.StartedOn.ToString("yyyy-MM-dd"),
                        Enrolled = campaignReports.Count()
                    };
                    response.Success = true;
                    response.Message = "Phishing Campaign Single Details";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error! Something went wrong.";
                response.Exception = ex.Message;
            }
            return response;
        }
        [HttpGet("GetSinglePhishingCampaignHistoryGraphDataById")]
        public async Task<ServiceResponse<RiskHistoryDTO>> GetSinglePhishingCampaignHistoryGraphDataById(string Id)
        {
            ServiceResponse<RiskHistoryDTO> response = new();
            response.Data = new();
            try
            {
                var userReports = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == Id && x.IsDeleted == false);
                if (userReports is not null && userReports.Any())
                {
                    response.Data.Data.Add(0);
                    response.Data.Dates.Add(string.Empty);
                    var reportsGroups = userReports.GroupBy(x => x.DateUpdated);
                    foreach (var report in reportsGroups)
                    {
                        response.Data.Data.Add(StaticFunctions.CalculatePhishingRisk(report.Count(), userReports.Count(x => x.Click)));
                        response.Data.Dates.Add(report.Key?.ToString("MM-dd-yyyy"));
                    }
                    response.Success = true;
                    response.Message = "Single campaign graph data.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Exception = ex.Message;
                response.Message = "Error! Something went wrong.";
            }
            return response;
        }
        [HttpGet("GetPhishingCampaignHistoryUserReoprtsOverviewById")]
        public async Task<ServiceResponse<PhishingUserReportOverviewDTO>> GetPhishingCampaignHistoryUserReoprtsOverviewById(string Id)
        {
            ServiceResponse<PhishingUserReportOverviewDTO> response = new();
            response.Data = new();
            try
            {
                var userReports = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == Id && x.IsDeleted == false);
                if (userReports is not null && userReports.Any())
                {
                    int total = userReports.Count();

                    response.Data = new()
                    {
                        Total = total == 0 ? 1 : total,
                        Deliverd = userReports.Count(x => x.Deliverd),
                        DeliverdPercent = Math.Round(((decimal)userReports.Count(x => x.Deliverd) / (decimal)total) * 100),
                        Opened = userReports.Count(x => x.Opened),
                        OpenedPercent = Math.Round(((decimal)userReports.Count(x => x.Opened) / (decimal)total) * 100),
                        Clicked = userReports.Count(x => x.Click),
                        ClickedPercent = Math.Round(((decimal)userReports.Count(x => x.Click) / (decimal)total) * 100),
                        QRCodesScanned = userReports.Count(x => x.QRCodesScanned),
                        QRCodesScannedPercent = Math.Round(((decimal)userReports.Count(x => x.QRCodesScanned) / (decimal)total) * 100),
                        Replies = userReports.Count(x => x.Reply),
                        RepliesPercent = Math.Round(((decimal)userReports.Count(x => x.Reply) / (decimal)total) * 100),
                        AttachmentOpend = userReports.Count(x => x.AttachmentOpend),
                        AttachmentOpendPercent = Math.Round(((decimal)userReports.Count(x => x.AttachmentOpend) / (decimal)total) * 100),
                        Macro = userReports.Count(x => x.Macro),
                        MacroPercent = Math.Round(((decimal)userReports.Count(x => x.Macro) / (decimal)total) * 100),
                        DataEntered = userReports.Count(x => x.DataEntered),
                        DataEnteredPercent = Math.Round(((decimal)userReports.Count(x => x.DataEntered) / (decimal)total) * 100),
                        Reported = userReports.Count(x => x.Reported),
                        ReportedPercent = Math.Round(((decimal)userReports.Count(x => x.Reported) / (decimal)total) * 100),
                        Bounce = userReports.Count(x => x.Bounced),
                        BouncePercent = Math.Round(((decimal)userReports.Count(x => x.Bounced) / (decimal)total) * 100),
                    };
                    response.Success = true;
                    response.Message = "Record found.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet("GetPhishingHistoryUserReportListById")]
        public async Task<ServiceResponse<List<UserPhishingReport>>> GetPhishingHistoryUserReportListById(string Id)
        {
            ServiceResponse<List<UserPhishingReport>> response = new();
            response.Data = new();
            try
            {
                var userReports = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.CampaignHistoryRowId == Id && x.IsDeleted == false);
                if (userReports is not null && userReports.Any())
                {
                    response.Data = userReports.OrderBy(x => x.DateCreated).ToList();
                    response.Success = true;
                    response.Message = "Record found.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpDelete("DeletePhishingCampaignById")]
        public async Task<ServiceResponse<string>> DeletePhishingCampaignById(long Id)
        {
            ServiceResponse<string> response = new();
            try
            {
                var campaign = await _unitOfWork.PhishingCampaignRepository.Delete(Id);
                response.Message = "Sorry! Something went wrong while deleting campaign";
                if (campaign.Success)
                {
                    response.Success = true;
                    response.Message = "Campaign has been deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
            }
            return response;
        }
        [HttpGet("GetPhishingCampaignById")]
        public async Task<ServiceResponse<PhishingCampaignDTO>> GetPhishingCampaignById(string Id)
        {
            ServiceResponse<PhishingCampaignDTO> response = new();
            response.Data = new();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var campaign = await _unitOfWork.PhishingCampaignRepository.GetByRowId(Guid.Parse(Id));
                if (campaign is not null)
                {
                    _mapper.Map(campaign, response.Data);
                    var template = await _unitOfWork.EmailTemplateRepository.GetById(campaign.TemplateId);
                    var domain = await _unitOfWork.PhishingDomainRepository.GetById(campaign.DomainId);
                    var landing = await _unitOfWork.RootDomainRepository.GetById(campaign.LandingPageId);
                    var groups = await _unitOfWork.UserGroupRepository.GetAll();
                    var categories = await _unitOfWork.PhishingCategoryRepository.GetAll();
                    var phishingRecords = await _unitOfWork.PhishingRecordRepository.GetAll();

                    var groupIds = new HashSet<string>(campaign.GroupIdList.Split(','));
                    var categoryIds = new HashSet<string>(campaign.CategoryIdList.Split(','));
                    var groupNames = groups.Where(g => groupIds.Contains(g.Id.ToString()))
                                            .Select(g => g.Name)
                                            .ToList();
                    var categoryNames = categories.Where(g => categoryIds.Contains(g.Id.ToString()))
                                                .Select(g => g.Title)
                                                .ToList();
                    response.Data.GroupIdList = campaign.GroupIdList == "0" ? "All Users" : String.Join(",", groupNames);
                    response.Data.CategoryIdList = String.Join(",", categoryNames);
                    response.Data.TemplateName = campaign.TemplateId == 0 ? "Full Random" : template.Title;
                    response.Data.DomainName = domain.DomainLink;
                    response.Data.LandingPageName = landing.RootName;
                    response.Success = true;
                    response.Message = "Phishing campaign.";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Something went wrong while fetching data.";
                response.Success = false;
            }
            return response;
        }
        [HttpPost("UpdatePhishingCampaignV2")]
        public async Task<ServiceResponse<string>> UpdatePhishingCampaignV2(PhishingCampaignDTO data)
        {
            ServiceResponse<string> response = new();
            PhishingCampaign campaign = new();
            List<UserPhishingReport> userReports = new();
            try
            {
                if (data is not null)
                {
                    var result = await _unitOfWork.PhishingCampaignRepository.GetById(data.Id);
                    if (result is not null)
                    {
                        result.Name = data.Name;
                        result.TemplateId = data.TemplateId;
                        result.DomainId = data.DomainId;
                        result.LandingPageId = data.LandingPageId;
                        result.Frequency = data.Frequency;
                        result.StartDate = data.StartDate;
                        result.FromTime = data.FromTime;
                        result.ToTime = data.ToTime;
                        result.OverDays = data.OverDays;
                        result.OverPeriod = data.OverPeriod;
                        result.TrackDays = data.TrackDays;
                        result.TrackPeriod = data.TrackPeriod;
                        result.BusinessDays = data.BusinessDays;
                        result.IsSchedule = data.IsSchedule;
                        result.TrackReplies = data.TrackReplies;
                        result.Hide = data.Hide;
                        result.AdminId = data.AdminId;
                        result.Status = data.Status;
                        result.TimeZone = data.TimeZone; var updatedResponse = await _unitOfWork.PhishingCampaignRepository.Update(result);
                        if (updatedResponse is not null && updatedResponse.Success)
                        {
                            response.Success = true;
                            response.Message = "Campaign updated successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Something went wrong while updating data.";
            }
            return response;
        }
        [HttpPost("ClonePhishingCampaignV2")]
        public async Task<ServiceResponse<string>> ClonePhishingCampaignV2(PhishingCampaignDTO data)
        {
            ServiceResponse<string> response = new();
            List<UserPhishingReport> userReports = new();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                if (data is not null)
                {
                    var result = await _unitOfWork.PhishingCampaignRepository.GetById(data.Id);
                    if (result is not null)
                    {
                        result.Name = data.Name;
                        result.Id = 0;
                        result.RowId = new Guid();
                        result.DateCreated = DateTime.UtcNow;
                        result.DateUpdated = new DateTime();
                        var updatedResponse = await _unitOfWork.PhishingCampaignRepository.Add(result);
                        if (updatedResponse is not null && updatedResponse.Success)
                        {
                            List<int> groupsIds = new List<int>(Array.ConvertAll(updatedResponse.Data.GroupIdList.Split(','), int.Parse));
                            var adminUsers = await _unitOfWork.AdminUserRepository.GetAll(x => x.AdminId == userId);
                            var users = groupsIds.Contains(0) ? adminUsers.ToList() : adminUsers.Where(obj => groupsIds.Contains(obj.GroupId)).ToList();
                            // Set Email Template and save user records
                            foreach (var user in users)
                            {
                                string link = APIURL.BaseUrl + "service" + "/" + updatedResponse.Data.RowId.ToString() + "/" + user.RowId.ToString();
                                UserPhishingReport report = new()
                                {
                                    UserRowId = user.RowId.ToString(),
                                    FullName = user.FirstName + " " + user.LastName,
                                    Email = user.Email,
                                    CampaignId = updatedResponse.Data.RowId.ToString(),
                                    AdminId = userId,
                                    AnchorLink = link
                                };
                                userReports.Add(report);
                            }
                            await _unitOfWork.UserPhishingReportRepository.AddMultiple(userReports);
                            switch (data.Frequency)
                            {
                                case CampaignFrequency.OneTime:
                                    //send emails in overdays , the purpose of loop here is that it set campaign according to overdays and send emails in multiple days in batches
                                    for (int i = 1; i <= data.OverDays; i++)
                                    {
                                        _hangfireServices.SchduleOneTimeCampaign((int)updatedResponse.Data.Id, ModuleType.PhishingModule, data.StartDate, data.IsSchedule, data.BusinessDays, data.Frequency);
                                        data.StartDate.AddDays(i);
                                    }
                                    break;
                                default:
                                    _hangfireServices.ScheduleCampaign((int)updatedResponse.Data.Id, ModuleType.PhishingModule, data.Frequency, data.StartDate, data.IsSchedule, data.BusinessDays);
                                    break;
                            }
                            response.Success = true;
                            response.Message = "Campaign cloned successfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Something went wrong while cloning data.";
            }
            return response;
        }
        [HttpGet("GetUserPhishingBroswerData")]
        public async Task<ServiceResponse<BrowserDTO>> GetUserPhishingBroswerData()
        {
            ServiceResponse<BrowserDTO> response = new();
            response.Data = new();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userReports = await _unitOfWork.UserPhishingReportRepository.GetAll(x => x.AdminId == userId && x.IsDeleted == false);
                if (userReports is not null && userReports.Any())
                {
                    response.Data = new()
                    {
                        Chrome = 10,//userReports.Count(x => x.Browser == BrowserNames.Chrome.ToString()),
                        Edge = 11,//userReports.Count(x => x.Browser == BrowserNames.Edge.ToString()),
                        Firefox =14,// userReports.Count(x => x.Browser == BrowserNames.Firefox.ToString()),
                        Safari = 6,//userReports.Count(x => x.Browser == BrowserNames.Safari.ToString())
                    };
                    response.Success = true;
                    response.Message = "Record found.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpGet("UpdatePhishingCampaignStatus")]
        public async Task<ServiceResponse<string>> UpdatePhishingCampaignStatus(string id)
        {
            ServiceResponse<string> response = new();
            try
            {
                if (!string.IsNullOrWhiteSpace(id))
                {
                    // Fetch the campaign by the provided ID
                    var result = await _unitOfWork.PhishingCampaignRepository.GetByRowId(Guid.Parse(id));
                    if (result is not null)
                    {
                        // Calculate the campaign end date based on its StartDate and OverDays
                        DateTime endDate = result.StartDate.AddDays(result.OverDays);

                        // Compare the current date with the end date to determine if the campaign is still active
                        if (DateTime.Now <= endDate)
                        {
                            // Campaign is still active
                            result.Status = CampaignStatus.Active;
                        }
                        else
                        {
                            // Campaign period has ended
                            result.Status = CampaignStatus.Closed;
                        }

                        // Update the campaign in the repository
                        var updateResponse = await _unitOfWork.PhishingCampaignRepository.Update(result);
                        if (updateResponse is not null && updateResponse.Success)
                        {
                            response.Success = true;
                            response.Message = "Campaign status updated successfully.";
                        }
                        else
                        {
                            response.Success = false;
                            response.Message = "Failed to update campaign status.";
                        }
                    }
                    else
                    {
                        response.Success = false;
                        response.Message = "Campaign not found.";
                    }
                }
                else
                {
                    response.Success = false;
                    response.Message = "Invalid campaign ID.";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Message = "Something went wrong while updating the campaign status.";
            }

            return response;
        }



        #endregion
    }
}
