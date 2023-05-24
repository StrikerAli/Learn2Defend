using Azure.Core;
using BHW.Client.Pages.QuizComponent.QuizAnswer;
using BHW.Client.Pages.QuizComponent.Quizes;
using BHW.Client.Pages.QuizComponent.QuizType;
using BHW.Common.DTO.AuthDTO;
using BHW.Common.DTO.QuizCategoriesDTO;
using BHW.Common.DTO.QuizDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Radzen;
using System.Security.Claims;
using Quiz = BHW.Data.Infrastructure.Entities.Quiz;

namespace BHW.Server.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly ILogger<QuizController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _dbContext;
        public QuizController(IUnitOfWork unitOfWork, ILogger<QuizController> logger, ApplicationDbContext dbContext)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _dbContext = dbContext;
        }

        #region Add Quiz
        [HttpPost("Add")]
        public async Task<ActionResult<ServiceResponse<string>>> AddQuiz(QuizDTO request)
        {
            ServiceResponse<string> result = new ServiceResponse<string>();
            try
            {
                Quiz quiz = new()
                {
                    Title = request.Title,
                    Description = request.Description,
                    CategoryId = request.QuizCategoryId,
                    IsDuplicate = request.IsDuplicate,
                    Icon = request.Icon,
                };
                var response = await _unitOfWork.QuizRepository.Add(quiz);

                if (response.Success)
                {
                    List<QuizQuestions> quizQuestions = new List<QuizQuestions>();
                    foreach (var item in request.QuizQuestions)
                    {
                        QuizQuestions quizesAnswer = new()
                        {
                            QuizId = response.Data.Id,
                            QuizQuestionImageId =item.ImageId !=null? item.ImageId: 0,
                            VideoUrl = !string.IsNullOrEmpty(item.YouTubeVideoLink) ? item.YouTubeVideoLink : "",
                            Questions = item.Question,
                            IsRequired = request.IsRequired,
                        };
                        var QuizQuestionResponse = await _unitOfWork.QuizQuestionRepository.Add(quizesAnswer);
                        if (QuizQuestionResponse.Success)
                        {

                            List<QuizesAnswers> quizesAnswers = new List<QuizesAnswers>();
                            foreach (var OptionsDTO in item.AnserAnswers)
                            {
                                QuizesAnswers quizesAnswerDto = new()
                                {
                                    QuizQuestionId = QuizQuestionResponse.Data.Id,
                                    IsCorrectAnswer = OptionsDTO.IsCorrectAnswer,
                                    Answer = OptionsDTO.Answer,
                                };
                                quizesAnswers.Add(quizesAnswerDto);
                            }

                            var quizAnswersResponse = await _unitOfWork.QuizAnswersRepository.AddMultiple(quizesAnswers);
                            
                        }
                    }
                        result.Success = true;
                        result.Message = "Quiz added successfully.";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex.Message;
                result.Message = "Error! Something went wrong during adding quiz.";
                result.Success = false;
            }
            return result;
        }


        #endregion

        #region Get Quiz 
        [HttpGet("GetQuizByCategoryId")]
        public async Task<ActionResult<ServiceResponse<Quiz>>> GetQuizByCategoryId(int categoryId) 
        {
            ServiceResponse<Quiz> response = new ServiceResponse<Quiz>();
            try
            {
                response.Data = _unitOfWork.QuizRepository.GetAll().Where(x => x.CategoryId == categoryId).FirstOrDefault();
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Exception = ex.Message;
                response.Message = "Error! something went wrong.";
            }
             return response;
        }
        [HttpGet("All/Quiz")]
        public ServiceResponse<List<Quiz>> GetAllQuiz(int PageNumber = 1, int PageSize = 10, string Contains = "")
        {
            var response = _unitOfWork.QuizRepository.GetAll().OrderByDescending(x => x.Id).ToList();
            if (response.Count != 0)
            {
                return new ServiceResponse<List<Quiz>>
                {
                    Data = response,
                    Message = "Quizes Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<Quiz>>
            {
                Data = response,
                Message = "Quizes Not Found!",
                Success = false
            };
        }
        #endregion

        #region Get Quiz By Id 
        [HttpGet("GetById/{Id}")]
        public ServiceResponse<Quiz> GetById(string Id)
        {
            var response = _unitOfWork.QuizRepository.GetById(Convert.ToInt64(Id));
            return new ServiceResponse<Quiz>
            {
                Data = response,
                Message = "Quize Fetched Successfully!"
            };
        }
        #endregion

        #region Update Quiz
        [HttpPut("Update-Quiz")]
        public async Task<ServiceResponse<Quiz>> UpdateQuiz(Quiz request)
        {
            var getExisting = _unitOfWork.QuizRepository.GetById(Convert.ToInt64(request.Id));
            if (getExisting != null)
            {
                getExisting.Title = request.Title ?? getExisting.Title;
                getExisting.Description = request.Description ?? getExisting.Description;
                getExisting.Icon = request.Icon ?? getExisting.Icon;
                try
                {
                    var response = await _unitOfWork.QuizRepository.Update(getExisting);
                    if (!response.Success)
                    {
                        return response;
                    }
                    return response;
                }
                catch (Exception ex)
                {
                    return new ServiceResponse<Quiz>() { Success = false, Message = "Exception: " + ex.Message.ToString() };
                }
            }
            return new ServiceResponse<Quiz>() { Success = false, Message = "Exception: " };



        }
        #endregion

        #region Add Quiz Questions
        [HttpPost("Add-Quiz-Questions")]
        public async Task<ActionResult<ServiceResponse<QuizQuestions>>> AddQuizQuestions(QuizQuestionDTO request)
        {
            QuizQuestions quiz = new()
            {
                Questions = request.Question,
                QuizId = request.QuizId
            };
            var response = await _unitOfWork.QuizQuestionRepository.Add(quiz);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        #endregion

        #region Get Quiz Question
        [HttpGet("All/QuizQuestion")]
        public ServiceResponse<List<QuizQuestions>> GetAllQuizQuestion(int PageNumber = 1, int PageSize = 10, string Contains = "")
        {
            var response = _unitOfWork.QuizQuestionRepository.GetAll().ToList();
            if (response.Count != 0)
            {
                return new ServiceResponse<List<QuizQuestions>>
                {
                    Data = response,
                    Message = "Quizes Questions Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<QuizQuestions>>
            {
                Data = response,
                Message = "Quizes Questions Not Found!",
                Success = false
            };
        }
        [HttpGet("GetAllQuizQuestions")]
        public ServiceResponse<List<QuizQuestions>> GetAllQuizQuestions()
        {
            ServiceResponse<List<QuizQuestions>> response = new ServiceResponse<List<QuizQuestions>>();
            try
            {
                response.Data = _unitOfWork.QuizQuestionRepository.GetAll().ToList();
                if (response.Data.Count != 0)
                {
                    response.Success = true;
                    response.Message = "Quize Questions Fetched Successfully!";

                }
            }
            catch (Exception ex)
            {

                response.Success = false;
                response.Message = "Error!" + ex.Message;
            }
            return response;
        }
        #endregion

        #region Add Quiz Answers
        [HttpPost("Quiz-Answers/Add")]
        public async Task<ActionResult<ServiceResponse<QuizQuestions>>> AddQuizAnswers(QuizAnswersDTO request)
        {
            List<QuizesAnswers> quizesAnswers = new List<QuizesAnswers>();

            foreach (var item in request.Answer)
            {
                QuizesAnswers quiz = new();

                quiz.QuizQuestionId = request.QuizQuestionId;
                quiz.Answer = item.Answer;
                quiz.IsCorrectAnswer = item.IsCorrectAnswer;
                quizesAnswers.Add(quiz);

            }
            var response = await _unitOfWork.QuizAnswersRepository.AddMultiple(quizesAnswers);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        #endregion

        #region Get Quiz Answers
        [HttpGet("All/Correct-Answers")]
        public ServiceResponse<List<QuizesAnswers>> GetAllQuizAnswers(int PageNumber = 1, int PageSize = 10, string Contains = "")
        {
            var response = _unitOfWork.QuizAnswersRepository.GetAll().ToList();
            if (response.Count != 0)
            {
                return new ServiceResponse<List<QuizesAnswers>>
                {
                    Data = response,
                    Message = "Quizes Answers Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<QuizesAnswers>>
            {
                Data = response,
                Message = "Quizes Answers Not Found!",
                Success = false
            };
        }
        #endregion

        #region Quiz Category
        [HttpPost("Add-Quiz-Category")]
        public async Task<ActionResult<ServiceResponse<Quiz>>> AddQuizCategory(QuizCategoriesDto request)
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

        [HttpGet("All/Quiz-Categories")]
        public ServiceResponse<List<QuizCategories>> GetAllQuizCategories(string Contains = "")
        {
            var response = _unitOfWork.QuizCategoryRepository.GetAll().ToList();
            //var response = _dbContext.QuizCategories.ToList();
            if (response.Count != 0)
            {
                return new ServiceResponse<List<QuizCategories>>
                {
                    Data = response,
                    Message = "Quizes Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<QuizCategories>>
            {
                Data = response,
                Message = "Quizes Categories Not Found!",
                Success = false
            };
        }

        [HttpPost("Add-Quiz-Type")]
        public async Task<ActionResult<ServiceResponse<Data.Infrastructure.Entities.QuizQuestionTypes>>> AddQuizType(QuizTypeDto request)
        {
            Data.Infrastructure.Entities.QuizQuestionTypes quizType = new()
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

        [HttpGet("All/Quiz-Types")]
        public ServiceResponse<List<Data.Infrastructure.Entities.QuizQuestionTypes>> GetAllQuizTypes(string Contains = "")
        {
            var response = _unitOfWork.QuizQuestionTypesRepository.GetAll().OrderByDescending(x => x.Id).ToList();
            if (response.Count != 0)
            {
                return new ServiceResponse<List<Data.Infrastructure.Entities.QuizQuestionTypes>>
                {
                    Data = response,
                    Message = "Quizes Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<Data.Infrastructure.Entities.QuizQuestionTypes>>
            {
                Data = response,
                Message = "Quizes Categories Not Found!",
                Success = false
            };
        }

        [HttpPost("UpdateQuizQuiestions")]
        public async Task<ServiceResponse<string>> UpdateQuizQuiestions(QuizQuestionDTO req)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                if (req != null)
                {
                    QuizQuestions quizesAnswer = new()
                    {
                        QuizId = req.QuizId,
                        QuizQuestionImageId = req.ImageId != null ? req.ImageId : 0,
                        VideoUrl = !string.IsNullOrEmpty(req.YouTubeVideoLink) ? req.YouTubeVideoLink : "",
                        Questions = req.Question,
                    };
                    var QuizQuestionResponse = await _unitOfWork.QuizQuestionRepository.Add(quizesAnswer);
                    if (QuizQuestionResponse.Success)
                    {

                        List<QuizesAnswers> quizesAnswers = new List<QuizesAnswers>();
                        foreach (var OptionsDTO in req.AnserAnswers)
                        {
                            QuizesAnswers quizesAnswerDto = new()
                            {
                                QuizQuestionId = QuizQuestionResponse.Data.Id,
                                IsCorrectAnswer = OptionsDTO.IsCorrectAnswer,
                                Answer = OptionsDTO.Answer,
                            };
                            quizesAnswers.Add(quizesAnswerDto);
                        }

                        var quizAnswersResponse = await _unitOfWork.QuizAnswersRepository.AddMultiple(quizesAnswers);
                        if (quizAnswersResponse != null)
                        {
                            response.Success = true;
                            response.Message = "Quiz questions added successfully.";
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error!" + ex.Message;
            }
              return response;
        }
        [HttpDelete("DeleteQuizById")]
        public async Task<ServiceResponse<string>> DeleteQuizById(int id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                var result =await _unitOfWork.QuizRepository.Delete(id);
                if (result != null)
                {
                    response.Success = true;
                    response.Message = "Quiz has been deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error!" + ex.Message;
                response.Exception = ex.Message;
            }
            return response;
        }
        #endregion
        [HttpPost("UpdateSingleQuestion")]
        public async Task<ServiceResponse<string>> UpdateSingleQuestion(QuizQuestionDTO questionDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {  
                var question = _unitOfWork.QuizQuestionRepository.GetFirst(x=>x.Id ==questionDTO.QuestionId);
                if (question != null) 
                {
                    question.Questions = questionDTO.Question;
                    var result = await _unitOfWork.QuizQuestionRepository.Update(question);
                    if (result.Success)
                    {
                        response.Success = true;
                        response.Message = "Question updated.";
                    }
                }
                
            }
            catch (Exception ex)
            {
                response.Message = "Error!" + ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteSingleQuestionById")]
        public async Task<ServiceResponse<string>> DeleteSingleQuestionById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                var result =await _unitOfWork.QuizQuestionRepository.Delete(Id);
                if (result.Success)
                {
                      response.Success = true;
                      response.Message = "Question deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error!" + ex.Message;
            }
            return response;
        }
        [HttpPost("UpdateSingleAnswer")]
        public async Task<ServiceResponse<string>> UpdateSingleAnswer(OptionsDTO answerDTO)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                var answer = _unitOfWork.QuizAnswersRepository.GetFirst(x => x.Id == answerDTO.Id);
                if (answer != null)
                {
                    answer.Answer = answerDTO.Answer;
                    answer.IsCorrectAnswer = answerDTO.IsCorrectAnswer;
                    var result = await _unitOfWork.QuizAnswersRepository.Update(answer);
                    if (result.Success)
                    {
                        response.Success = true;
                        response.Message = "Answer updated.";
                    }
                }

            }
            catch (Exception ex)
            {
                response.Message = "Error!" + ex.Message;
            }
            return response;
        }
        [HttpDelete("DeleteSingleAnswerById")]
        public async Task<ServiceResponse<string>> DeleteSingleAnswerById(int Id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            try
            {
                var result = await _unitOfWork.QuizAnswersRepository.Delete(Id);
                if (result.Success)
                {
                    response.Success = true;
                    response.Message = "Answer deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error!" + ex.Message;
            }
            return response;
        }
    }
}