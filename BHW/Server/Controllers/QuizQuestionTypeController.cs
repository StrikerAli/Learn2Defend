using BHW.Common.DTO.QuizCategoriesDTO;
using BHW.Common.DTO.QuizDTO;
using BHW.Common.DTO.QuizQuestionTypesDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Mvc;

namespace BHW.Server.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class QuizQuestionTypeController : ControllerBase
    {
        private readonly ILogger<QuizQuestionTypeController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public QuizQuestionTypeController(IUnitOfWork unitOfWork, ILogger<QuizQuestionTypeController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #region Add Quiz Question Types
        [HttpPost("Add")]
        public async Task<ActionResult<ServiceResponse<QuizQuestionTypes>>> AddQuizQuestionType (QuizQuestionTypesDto quizQuestionDTO)
        {
            QuizQuestionTypes quizQuestionTypes = new()
            {
                Title = quizQuestionDTO.Title,
            };
            var response = await _unitOfWork.QuizQuestionTypesRepository.Add(quizQuestionTypes);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        #endregion

        #region Get Quiz Question Types 
        [HttpGet("All/Quiz-Question-Types")]
        public async Task<ServiceResponse<List<QuizQuestionTypes>>> GetAllQuizyQuestionTypes(int PageNumber = 1, int PageSize = 10, string Contains = "")
        {
            var response =await _unitOfWork.QuizQuestionTypesRepository.GetAll();
            if (response.Count() != 0)
            {
                return new ServiceResponse<List<QuizQuestionTypes>>
                {
                    Data = response.OrderByDescending(x => x.Id).ToList(),
                    Message = "Quiz Categories Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<QuizQuestionTypes>>
            {
                Data = response.ToList(),
                Message = "Quiz Categories Not Found!",
                Success = false
            };
        }
        #endregion

        #region Get QuizQuestionTypes By Id 
        [HttpGet("GetById/{Id}")]
        public async Task<ServiceResponse<QuizQuestionTypes>> GetById(string Id)
        {
            var response =await _unitOfWork.QuizQuestionTypesRepository.GetById(Convert.ToInt64(Id));
            return new ServiceResponse<QuizQuestionTypes>
            {
                Data = response,
                Message = "Quiz Question Types Fetched Successfully!"
            };
        }
        #endregion

        #region Update Quiz Question Types
        [HttpPut("Update-UpdateQuizQuestionTypes/{Id}")]
        public async Task<ServiceResponse<QuizQuestionTypes>> UpdateQuizQuestionTypes(QuizDTO request, string Id)
        {
            var getExisting =await _unitOfWork.QuizQuestionTypesRepository.GetById(Convert.ToInt64(Id));
            if (getExisting != null)
            {
                getExisting.Title = request.Title ?? getExisting.Title;
                try
                {
                    var response = await _unitOfWork.QuizQuestionTypesRepository.Update(getExisting);
                    if (!response.Success)
                    {
                        return response;
                    }
                    return response;
                }
                catch (Exception ex)
                {
                    return new ServiceResponse<QuizQuestionTypes>() { Success = false, Message = "Exception: " + ex.Message.ToString() };
                }
            }
            return new ServiceResponse<QuizQuestionTypes>() { Success = false, Message = "Exception: " };



        }
        #endregion

    }
}
