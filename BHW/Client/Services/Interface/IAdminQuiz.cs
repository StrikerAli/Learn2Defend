using BHW.Common.AdminModels;
using BHW.Common.DTO.AdminDTO;
using BHW.Common.DTO.EmployeeQuizDTO;
using BHW.Common.Models;
using BHW.Common.ResponseModel;
using BHW.Common.VM;
using BHW.Data.Infrastructure.Entities;
using QuizCategory = BHW.Data.Infrastructure.Entities.QuizCategories;

namespace BHW.Client.Services.Interface
{
    public interface IAdminQuiz
    {
        Task<ServiceResponse<List<DeliveryStatus>>> SaveCreateQuiz(CreateQuizDTO data);
        Task<ServiceResponse<QuestionsVM>> GetAllQuestions(string quId);
        Task<ServiceResponse<string>> SaveEmployeeQuiz(QuizRecordDTO quizRecord);
        Task<ServiceResponse<QuizRecordDTO>> GetEmployeeRecordById(string empId);
        Task<ServiceResponse<QuizRecordDTO>> GetEmployeeRecordByEmail(string email);
        Task<ServiceResponse<List<CreateQuizDTO>>> GetAllAdminQuizList();
        Task<ServiceResponse<List<QuizRecord>>> GetQuizReportDetails(string uniqueId);
        Task<ServiceResponse<string>> SendReportEmail(string email, string quizUniqueId);
        Task<ServiceResponse<QuestionsVM>> DisplayQuizQuestions(int Id);
        Task<ServiceResponse<string>> DeleteAdminQuizById(string id);
        Task<ServiceResponse<List<DeliveryStatus>>> SaveAdminCourse(AdminCourseDTO req);
        Task<ServiceResponse<List<AdminScheduleJob>>> GetAllAdminScheduleJobs();
        Task<ServiceResponse<string>> DeleteAdminScheduleJobById(int id);
        Task<ServiceResponse<AnalyticsModel>> GetCampaignAnalytics(string id);
        Task<ServiceResponse<AnalyticsModel>> GetTrainingAnalytics(string id);
    }
}
