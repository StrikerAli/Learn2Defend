using BHW.Client.PaginationModels;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface IQuizAnswerService
    {
        QuizesAnswers QuizesAnswers { get; }
        Task Initialize();
        Task<List<QuizesAnswers>> GetQuizesAnswers(Pagination page);
        Task<QuizesAnswers> GetQuizesAnswers(int id);
        Task DeleteQuizesAnswers(int id);
        Task AddQuizesAnswers(QuizesAnswers quizesAnswers);
        Task UpdateQuizesAnswers(QuizesAnswers quizesAnswers);
    }
}
