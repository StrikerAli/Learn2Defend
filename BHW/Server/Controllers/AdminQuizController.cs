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

namespace BHW.Server.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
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
        [HttpPost("Save-Create-Quiz")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<string>>> SaveCreateQuiz(CreateQuizDTO data)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            response.Message = "success";
            Guid guid = Guid.NewGuid();
            string quizLink = string.Empty;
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
                quizLink = "https://training.knowbe4.com/ui/dashboard?qid=" + guid.ToString(); ;
                var result = await _unitOfWork.AdminRepositrory.Add(obj);
                if (result.Success && data.Emails.Any())
                {
                    var emailsList =data.Emails.Split(',');
                    foreach (var email in emailsList) 
                    {
                        string link = quizLink;
                        EmailServices.SendEmail(_config, link, email, "Quiz Link");
                    }
                }
                else if(result.Success && data.CSVFILE.Any())
                {
                    string emails = data.CSVFILE.Replace(";", ",").Replace(" ", ",");
                    var emailsList = emails.Split(',');
                    foreach (var email in emailsList)
                    {
                        string link = quizLink;
                        EmailServices.SendEmail(_config, link, email, "Quiz Link");
                    }
                }
            }
            return response;
        }
    }
}
