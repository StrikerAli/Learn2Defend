using BHW.Client.Pages.QuizComponent.Quizes;
using BHW.Common.DTO.AuthDTO;
using BHW.Common.DTO.QuizCategoriesDTO;
using BHW.Common.DTO.QuizDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using QuizCategory = BHW.Data.Infrastructure.Entities.QuizCategories;

namespace BHW.Server.Controllers
{
     [Route("api/v1/[controller]")]
    [ApiController]
    public class QuizCategoriesController : ControllerBase
    {
        private readonly ILogger<QuizCategoriesController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public QuizCategoriesController(IUnitOfWork unitOfWork, ILogger<QuizCategoriesController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        #region Add Quiz Category
        [HttpPost("Add")]
        public async Task<ActionResult<ServiceResponse<QuizCategory>>> AddQuiz(QuizDTO request)
        {
            QuizCategory quizCategory = new()
            {
                Title = request.Title,
                Description = request.Description,
                IsActive = true,
            };
            var response = await _unitOfWork.QuizCategoryRepository.Add(quizCategory);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        #endregion

        #region Get QuizCategory 
        [HttpGet("All/Quiz-Categories")]
        public async Task<ServiceResponse<List<QuizCategory>>> GetAllQuizCategories(int PageNumber = 1, int PageSize = 10, string Contains = "")
        {
            var response =await _unitOfWork.QuizCategoryRepository.GetAll();
            if (response.Count() != 0)
            {
                return new ServiceResponse<List<QuizCategory>>
                {
                    Data = response.ToList(),
                    Message = "Quiz Categories Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<QuizCategory>>
            {
                Data = response.ToList(),
                Message = "Quiz Categories Not Found!",
                Success = false
            };
        }
        #endregion

        #region Get QuizCategory By Id 
        [HttpGet("GetById/{Id}")]
        public async Task<ServiceResponse<QuizCategory>> GetById(string Id)
        {
            var response =await _unitOfWork.QuizCategoryRepository.GetById(Convert.ToInt64(Id));
            return new ServiceResponse<QuizCategory>
            {
                Data = response,
                Message = "Quize Fetched Successfully!"
            };
        }
        #endregion

        #region Update QuizCategory
        [HttpPut("Update-QuizCategory/{Id}")]
        public async Task<ServiceResponse<QuizCategory>> UpdateQuiz(QuizDTO request, string Id)
        {
            var getExisting =await _unitOfWork.QuizCategoryRepository.GetById(Convert.ToInt64(Id));
            if (getExisting != null)
            {
                getExisting.Title = request.Title ?? getExisting.Title;
                getExisting.Description = request.Description ?? getExisting.Description;
                try
                {
                    var response = await _unitOfWork.QuizCategoryRepository.Update(getExisting);
                    if (!response.Success)
                    {
                        return response;
                    }
                    return response;
                }
                catch (Exception ex)
                {
                    return new ServiceResponse<QuizCategory>() { Success = false, Message = "Exception: " + ex.Message.ToString() };
                }
            }
            return new ServiceResponse<QuizCategory>() { Success = false, Message = "Exception: " };



        }
        #endregion


        #region Add Quiz Category Questions
        [HttpPost("Add-Quiz-Category")]
        public async Task<ActionResult<ServiceResponse<QuizQuestions>>> AddQuizQuestions(QuizQuestionDTO request)
        {
            QuizQuestions quizCategory = new()
            {
                Questions = request.Question,
                QuizId = request.QuizId
            };
            var response = await _unitOfWork.QuizQuestionRepository.Add(quizCategory);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        #endregion

        #region Get QuizCategory Question
        [HttpGet("All/QuizQuestion")]
        public async Task<ServiceResponse<List<QuizQuestions>>> GetAllQuizQuestion(int PageNumber = 1, int PageSize = 10, string Contains = "")
        {
            var response =await _unitOfWork.QuizQuestionRepository.GetAll();
            if (response.Count() != 0)
            {
                return new ServiceResponse<List<QuizQuestions>>
                {
                    Data = response.ToList(),
                    Message = "Quiz Categories Questions Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<QuizQuestions>>
            {
                Data = response.ToList(),
                Message = "Quiz Categories Questions Not Found!",
                Success = false
            };
        }
        #endregion

        #region Add QuizCategory Answers
        [HttpPost("QuizCategory-Answers/Add")]
        public async Task<ActionResult<ServiceResponse<QuizQuestions>>> AddQuizAnswers(QuizAnswersDTO request)
        {
            List<QuizesAnswers> quizesAnswers = new List<QuizesAnswers>();

            foreach (var item in request.Answer)
            {
                QuizesAnswers quizCategory = new();

                quizCategory.QuizQuestionId = request.QuizQuestionId;
                quizCategory.Answer = item.Answer;
                quizCategory.IsCorrectAnswer = item.IsCorrectAnswer;
                quizesAnswers.Add(quizCategory);

            }
            var response = await _unitOfWork.QuizAnswersRepository.AddMultiple(quizesAnswers);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        #endregion

        #region Get QuizCategory Answers
        [HttpGet("All/Correct-Answers")]
        public async Task<ServiceResponse<List<QuizesAnswers>>> GetAllQuizAnswers(int PageNumber = 1, int PageSize = 10, string Contains = "")
        {
            var response =await _unitOfWork.QuizAnswersRepository.GetAll();
            if (response.Count() != 0)
            {
                return new ServiceResponse<List<QuizesAnswers>>
                {
                    Data = response.ToList(),
                    Message = "Quiz Categories Answers Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<QuizesAnswers>>
            {
                Data = response.ToList(),
                Message = "Quiz Categories Answers Not Found!",
                Success = false
            };
        }
        #endregion

        #region QuizCategory Category
        [HttpPost("Add-QuizCategory-Category")]
        public async Task<ActionResult<ServiceResponse<QuizCategory>>> AddQuizCategory(QuizCategoriesDto request)
        {
            QuizCategories quizCategory = new()
            {
                Title = request.Title,
                Description = request.Description,
            };
            var quizCategoryResponse = await _unitOfWork.QuizCategoryRepository.Add(quizCategory);

            if (!quizCategoryResponse.Success)
            {
                return BadRequest(quizCategoryResponse);
            }

            return Ok(quizCategoryResponse);
        }

        //[HttpGet("All/Quiz-Categories")]
        //public ServiceResponse<List<QuizCategories>> GetAllQuizCategories(string Contains = "")
        //{
        //    var response = _unitOfWork.QuizCategoryRepository.GetAll().OrderByDescending(x => x.Id).ToList();
        //    if (response.Count != 0)
        //    {
        //        return new ServiceResponse<List<QuizCategories>>
        //        {
        //            Data = response,
        //            Message = "Quiz Categories Fetched Successfully!"
        //        };
        //    }
        //    return new ServiceResponse<List<QuizCategories>>
        //    {
        //        Data = response,
        //        Message = "Quiz Categories Categories Not Found!",
        //        Success = false
        //    };
        //}
        [HttpPost("Add-QuizCategory-Type")]
        public async Task<ActionResult<ServiceResponse<QuizQuestionTypes>>> AddQuizType(QuizTypeDto request)
        {
            QuizQuestionTypes quizType = new()
            {
                Title = request.Title
            };
            var quizTypeResponse = await _unitOfWork.QuizQuestionTypesRepository.Add(quizType);

            if (!quizTypeResponse.Success)
            {
                return BadRequest(quizTypeResponse);
            }

            return Ok(quizTypeResponse);
        }

        [HttpGet("All/QuizCategory-Types")]
        public async Task<ServiceResponse<List<QuizQuestionTypes>>> GetAllQuizTypes(string Contains = "")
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
                Message = "Quiz Categories Categories Not Found!",
                Success = false
            };
        }
        #endregion

    }
}
