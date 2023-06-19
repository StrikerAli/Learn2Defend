using BHW.Client.Pages.Phishing;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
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
    }
}
