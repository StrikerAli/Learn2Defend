using BHW.Common.DTO;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using BHW.Server.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.RegularExpressions;
using APIURL = BHW.QueryResource.APIUrls.APIUrls;

namespace BHW.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdminQuizController : ControllerBase
    {
        private readonly ILogger<QuizController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        public AdminQuizController(IUnitOfWork unitOfWork, ILogger<QuizController> logger,IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _config = config;
        }
        [HttpPost("SaveQuiz")]
        public async Task<ActionResult<ServiceResponse<string>>> SaveCreateQuiz([FromBody]CreateQuizDTO data)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
           
            Guid guid = Guid.NewGuid();
            string quizLink = string.Empty;
            try
            {
                if (data != null)
                {
                    CreateQuiz obj = new CreateQuiz()
                    {
                        QuizUniqueId = guid.ToString(),
                        AdminUserID = data.AdminUserID,
                        CategoryId = data.CategoryId,
                        ExpiryDate = data.ExpiryDate,
                        NumberOfQuestions = data.NumberOfQuestions,
                        ReleaseGrade = data.ReleaseGrade,
                        ShuffleQuestions = data.ShuffleQuestions,
                        SubmitMessage = data.SubmitMessage,
                        RequiredQuestions = data.RequiredQuestions,
                    };
                    //Create Quiz link
                    quizLink = APIURL.BaseUrl+ "QuizTest/qid=" + guid.ToString() +"/uid="+ guid.ToString();
                    string link = "Click the below link to start quiz \n" + quizLink;
                    //Save Create Quiz in Database
                    //var result = await _unitOfWork.AdminRepositrory.SaveCreateQuiz(obj);
                    var result = await _unitOfWork.CreateQuizRepository.Add(obj);
                    //send Emails To Employees
                    if (result.Success && data.Emails.Any())
                    {
                        string emails = data.Emails.Replace(";", ",").Replace(" ", ",").Replace("\n",",");
                        var emailsList = emails.Split(',');
                        foreach (var email in emailsList)
                        {
                            EmailServices.SendEmail(_config, link, email, "Quiz Link");
                        }
                        response.Message = "Quiz link has sent to all emails.";
                        response.Success = true;
                    }
                    else if (result.Success && data.CSVFILE.Any())
                    {
                        var fileLines = data.CSVFILE.Split(',');
                        foreach (var email in fileLines)
                        {
                            bool isEmail = Regex.IsMatch(email, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                            if (isEmail)
                            {
                                EmailServices.SendEmail(_config, link, email, "Quiz Link");
                            }
                        }
                        response.Message = "Quiz link has sent to all emails.";
                        response.Success = true;
                    }
                    else if (string.IsNullOrWhiteSpace(data.CSVFILE) && string.IsNullOrWhiteSpace(data.Emails))
                    {
                        link = "Here is the quiz link copy and share to respective members \n" + quizLink;
                        EmailServices.SendEmail(_config, link, "anwarlord@hotmail.com", "Quiz Link");
                        response.Data = quizLink;
                        response.Message = "QuizLink";
                        response.Success = true;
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
        [HttpGet("GetAdminQuizById")]
        public async Task<ActionResult<ServiceResponse<CreateQuiz>>> GetAdminQuizById(string id)
        {
            ServiceResponse<CreateQuiz> response = new ServiceResponse<CreateQuiz>();
            try
            {
                response.Data = _unitOfWork.CreateQuizRepository.GetAll().Where(x=> x.QuizUniqueId == id).FirstOrDefault();
                response.Message = "Sorry create quiz object not found.";
                if (response.Success && response.Data != null)
                {
                    response.Message = "Create quiz object.";
                }
            }
            catch (Exception ex)
            {
                response.Exception = ex.Message;
                response.Success = false;
            }
            return response;
        }
    }
}
