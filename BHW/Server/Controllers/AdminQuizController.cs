using BHW.Common.DTO.AdminDTO;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BHW.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminQuizController : ControllerBase
    {
        private readonly ILogger<QuizController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public AdminQuizController(IUnitOfWork unitOfWork, ILogger<QuizController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        [HttpPost]
        public async Task<ActionResult> SaveCreateQuiz(CreateQuiz data)
        {
            return Ok(_unitOfWork.AdminRepositrory.SaveCreateQuiz(data));
        }
    }
}
