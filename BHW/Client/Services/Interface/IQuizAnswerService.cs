using BHW.Client.PaginationModels;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface IQuizAnswerService
    {
        QuizesAnswers QuizesAnswers { get; }
        Task Initialize();
        Task<List<QuizesAnswers>> GetQuizesAnswers(Pagination page);
        Task<QuizesAnswers> GetQuizesAnswers(int id);
        Task<ServiceResponse<string>> DeleteQuizesAnswers(int id);
        Task AddQuizesAnswers(QuizesAnswers quizesAnswers);
        Task<ServiceResponse<string>> UpdateQuizesAnswers(QuizesAnswers quizesAnswers);
    }
}
