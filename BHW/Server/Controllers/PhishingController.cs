using BHW.Client.Pages.Phishing;
using BHW.Common.AdminModels;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.PostMarkDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.Enum;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Data.Migrations;
using BHW.QueryResource.APIUrls;
using BHW.QueryResource.Common;
using BHW.Server.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text.RegularExpressions;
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
        private readonly string rootDirectory;
        private static string templateString = string.Empty;
        private static string logo = string.Empty;
        public PhishingController(IUnitOfWork unitOfWork, ILogger<QuizController> logger, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _config = config;
            rootDirectory = @"C:\Learn2DefendData\";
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
                    var categoryData = _unitOfWork.PhishingCategoryRepository.GetAll().FirstOrDefault(x => x.Id == categoryDTO.Id);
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
        public ServiceResponse<List<PhishingCategoryDTO>> GetAllPhishingCategoriesList()
        {
            ServiceResponse<List<PhishingCategoryDTO>> response = new ServiceResponse<List<PhishingCategoryDTO>>();
            try
            {
                var list = _unitOfWork.PhishingCategoryRepository.GetAll().OrderByDescending(x => x.DateCreated).ToList();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list.Select(x => new PhishingCategoryDTO()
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
                        Title = templateDTO.Title ,
                        CategoryId =(int) templateDTO.CategoryId,
                        TemplateString = templateDTO.TemplateString,
                        Subject = templateDTO.Subject,
                        TemplateTypeId = templateDTO.TemplateTypeId};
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
                    var templateData = _unitOfWork.EmailTemplateRepository.GetAll().FirstOrDefault(x => x.Id == templateDTO.Id);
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
        public ServiceResponse<List<EmailTemplateDTO>> GetAllEmailTemplateList()
        {
            ServiceResponse<List<EmailTemplateDTO>> response = new ServiceResponse<List<EmailTemplateDTO>>();
            try
            {
                var categories = _unitOfWork.PhishingCategoryRepository.GetAll().OrderByDescending(x => x.DateCreated).ToList();
                var result =  _unitOfWork.EmailTemplateRepository.GetAll(x => x.TemplateTypeId == (int)TemplateType.PhishingTemplate && x.IsDeleted == false).OrderByDescending(x => x.DateCreated).ToList();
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
        public ServiceResponse<List<EmailTemplateDTO>> GetAllNotificationTemplateList()
        {
            ServiceResponse<List<EmailTemplateDTO>> response = new ServiceResponse<List<EmailTemplateDTO>>();
            try
            {
                var categories = _unitOfWork.NotifyTypeRepository.GetAll();
                var result = _unitOfWork.EmailTemplateRepository.GetAll(x=> x.TemplateTypeId == (int)TemplateType.NotifyTemplate && x.IsDeleted == false).OrderByDescending(x => x.DateCreated).ToList();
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
        public ServiceResponse<List<EmailTemplateDTO>> GetAllEmailTemplatesByCategoryId(int id)
        {
            ServiceResponse<List<EmailTemplateDTO>> response = new ServiceResponse<List<EmailTemplateDTO>>();
            try
            {
                var categories = _unitOfWork.PhishingCategoryRepository.GetAll();
                var result = _unitOfWork.EmailTemplateRepository.GetAll().Where(x => x.CategoryId == id).ToList();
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
        public ServiceResponse<List<EmailTemplateDTO>> GetAllEmailTemplatesByNotifyTypeId(int id)
        {
            ServiceResponse<List<EmailTemplateDTO>> response = new ServiceResponse<List<EmailTemplateDTO>>();
            try
            {
                var categories = _unitOfWork.NotifyTypeRepository.GetAll();
                var result = _unitOfWork.EmailTemplateRepository.GetAll().Where(x => x.CategoryId == id).ToList();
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
                        AllowSubmission = data.AllowSubmission
                    };
                    //Create phishing link
                    var domain = _unitOfWork.PhishingDomainRepository.GetById(data.DomainId);
                    var rootDomain = _unitOfWork.RootDomainRepository.GetById(data.RootDomainId);
                  //  quizLink = domain.DomainLink +"/"+rootDomain.RootName +"/" + guid.ToString() + "/";
                    quizLink = APIURL.BaseUrl + "service" + "/" + guid.ToString() + "/";
                    string link = quizLink;
                    //Save admin setup course in Database
                    var result = await _unitOfWork.AdminPhishingRepository.Add(obj);
                    var phishingCategory = _unitOfWork.PhishingCategoryRepository.GetById(data.CategoryId);
                    // Setup Background job
                    //if (data.IsSchedule)
                    //{
                    //    BackgroundJob job = new()
                    //    {
                    //        UserId = userId,
                    //        ModuleType = Convert.ToInt32(ModuleType.PhishingModule),
                    //        CampaignUniqueId = obj.PhishingUniqueId,
                    //        StartDate = Convert.ToDateTime(data.StartDate),
                    //        IsSend = false
                    //    };
                    //    var background =await _unitOfWork.BackgroundJobRepository.Add(job);
                    //    response.Message = "Phishing campaign has been schedule.";
                    //    response.Success = true;
                    //}
                    // Schedule Admin Notification
                    if (data.AdminNotifyId != 0)
                    {
                        var adminNotify = _unitOfWork.AdminNotificationRepository.GetFirst(x => x.UniqueId == data.AdminNotifyId);
                        if (adminNotify != null)
                        {
                            logo = adminNotify.LogoUrl;
                            templateString = adminNotify.NotifyTemplateString;
                            adminNotify.AdminId = userId;
                            adminNotify.EndDate = (DateTime)data.ExpiryDate;
                            adminNotify.CampaignName = "Phishing Campaign";
                            adminNotify.CampaignType = (int)ModuleType.PhishingModule;
                            adminNotify.CampaignUniqueId = obj.PhishingUniqueId;
                            var adminResult = _unitOfWork.AdminNotificationRepository.Update(adminNotify);
                        }
                    }
                    if (data.Random)
                    {
                        var templateList = _unitOfWork.EmailTemplateRepository.GetAll().ToList();
                        Random ran = new Random();
                        int randomIndex = ran.Next(0, templateList.Count());
                        template = templateList[randomIndex];
                    }
                    else
                    {
                        template =  _unitOfWork.EmailTemplateRepository.GetAll().FirstOrDefault(x => x.CategoryId == data.CategoryId);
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
                        var users = _unitOfWork.AdminUserRepository.GetAll().ToList();
                        if (users != null && users.Count > 0)
                        {
                            users.ForEach(x => userEmails.Add(x.Email));
                        }
                    }
                    else if (data.Groups != null && data.Groups.Count > 0)
                    {
                        foreach (var item in data.Groups)
                        {
                            var users = _unitOfWork.AdminUserRepository.GetAll(x => x.GroupId == item).ToList();
                            if (users != null && users.Count > 0)
                            {
                                users.ForEach(x => userEmails.Add(x.Email));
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
                            var user = _unitOfWork.AdminUserRepository.GetFirst(x => x.Email == email);
                            templateEmail = user != null ? templateEmail.Replace("{First_Name}", user.FirstName) : templateEmail.Replace("{First_Name}", " ");
                            templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN}", phishingCategory.Title);
                            templateEmail = templateEmail.Replace("{TRAINING_CAMPAIGN_END_AT}", data.ExpiryDate.ToString());
                            templateEmail = templateEmail.Replace("{LOGIN_LINK}", Template.LinkAnchorTag);
                            templateEmail = templateEmail.Replace("{LINK}", linkUrl);
                            templateEmail = templateEmail.Replace("{Logo}", logo);

                            //Add new User
                            int Id = default;
                            var userData = _unitOfWork.AdminUserRepository.GetAll().FirstOrDefault(x => x.Email == email);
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
                            var activeResult =await _unitOfWork.UserActiveCampaignRepository.Add(activeCampaign);
                          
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
        public ServiceResponse<List<AdminPhishingDTO>> GetAdminPhishingCampaignList()
        {
            ServiceResponse<List<AdminPhishingDTO>> response = new ServiceResponse<List<AdminPhishingDTO>>();
            try
            {
                int userId = Convert.ToInt32(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var categories = _unitOfWork.PhishingCategoryRepository.GetAll();
                var templates = _unitOfWork.EmailTemplateRepository.GetAll();   
                var result = _unitOfWork.AdminPhishingRepository.GetAll().Where(x => x.AdminUserID == userId).OrderByDescending(x => x.DateCreated).ToList();
                response.Message = "Record not found";
                if (result.Count() > 0)
                {
                    response.Data = (from t in result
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
                                         ExpiryDate = t.ExpiryDate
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

        [HttpGet("GetPhishingRecordByPhishingId")]
        public ServiceResponse<List<PhishingRecord>> GetPhishingRecordByPhishingId(string Id)
        {
            ServiceResponse<List<PhishingRecord>> response = new ServiceResponse<List<PhishingRecord>>();
            try
            {
                var list = _unitOfWork.PhishingRecordRepository.GetAll().Where(x=> x.PhishingUniqueId == Id).OrderByDescending(x => x.DateCreated).ToList();
                response.Message = "Record not found";
                if (list.Count() > 0)
                {
                    response.Data = list;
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
        #endregion

        #region User Phishing Link Tracking
        [HttpGet("TrackUserPhishingClick")]
        [AllowAnonymous]
        public async Task<ServiceResponse<string>> TrackUserPhishingClick(string phishingId, string userId)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            if (phishingId.Any() && userId.Any())
            {
                var userRecord = _unitOfWork.PhishingRecordRepository.GetAll().FirstOrDefault(x => x.UserUniqueId == userId && x.PhishingUniqueId == phishingId);
                if (userRecord != null)
                {
                    userRecord.IsClick = true;
                    var result = _unitOfWork.PhishingRecordRepository.Update(userRecord);
                }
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
                    var domain = _unitOfWork.PhishingDomainRepository.GetAll().FirstOrDefault(x => x.Id == domainDTO.Id);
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
        public ServiceResponse<List<PhishingDomainDTO>> GetAllPhishingDomainList()
        {
            ServiceResponse<List<PhishingDomainDTO>> response = new ServiceResponse<List<PhishingDomainDTO>>();
            try
            {
                var list = _unitOfWork.PhishingDomainRepository.GetAll();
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
                        
                        RootName= domainDTO.PageName,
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
                    var domain = _unitOfWork.RootDomainRepository.GetAll().FirstOrDefault(x => x.Id == domainDTO.Id);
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
        public ServiceResponse<List<RootDomainDTO>> GetAllRootDomainList()
        {
            ServiceResponse<List<RootDomainDTO>> response = new ServiceResponse<List<RootDomainDTO>>();
            try
            {
                var list = _unitOfWork.RootDomainRepository.GetAll();
                var domains = _unitOfWork.PhishingDomainRepository.GetAll();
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
                var quiz = _unitOfWork.AdminPhishingRepository.GetAll(x => x.PhishingUniqueId == id).FirstOrDefault();
                var users = _unitOfWork.PhishingRecordRepository.GetAll(x => x.PhishingUniqueId == id).ToList();
                var adminNotifications = _unitOfWork.AdminNotificationRepository.GetAll(x => x.CampaignUniqueId == id).ToList();
                var notifyTypes = _unitOfWork.NotifyTypeRepository.GetAll();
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
                        Enrolled = users.Count,
                        NotifyScheduleList = notifyScheduleList,
                        Failed = users.Count(x=> x.IsClick == true),
                        PronePercentage = Math.Round(((double)users.Count(x => x.IsClick == true) / (double)users.Count) * 100, 2),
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
    }
}
