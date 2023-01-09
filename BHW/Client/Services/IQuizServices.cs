using BHW.Client.PaginationModels;
using BHW.Common.DTO.AuthDTO;
using BHW.Common.DTO.QuizDTO;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services
{
    public interface IQuizServices
    {
        Quiz Quizes { get; }
        Task Initialize();
        Task<List<Quiz>> GetQuiz(Pagination page);
        Task<Quiz> GetQuiz(Int64 id);
        Task DeleteQuiz(Int64 id);
        Task<Quiz> AddQuiz(QuizDTO args);
        Task<Quiz> UpdateQuiz(QuizDTO args, Int64 id);
    }
}
