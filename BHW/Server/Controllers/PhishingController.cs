using BHW.Client.Pages.Phishing;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.QueryResource.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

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
                var list = _unitOfWork.PhishingCategoryRepository.GetAll();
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
                    { Title = templateDTO.Title , CategoryId = templateDTO.CategoryId,TemplateString = templateDTO.TemplateString};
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
                    templateData.Title = templateData.Title;
                    templateData.CategoryId = templateData.CategoryId;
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
                var categories = _unitOfWork.PhishingCategoryRepository.GetAll();
                var result =  _unitOfWork.EmailTemplateRepository.GetAll();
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
        #endregion
    }
}
