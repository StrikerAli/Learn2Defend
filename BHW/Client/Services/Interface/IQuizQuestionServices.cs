using BHW.Client.PaginationModels;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface IQuizQuestionServices
    {
        QuizQuestions QuizQuestion { get; }
        Task Initialize();
        Task<List<QuizQuestions>> Get(Pagination page);
        Task<QuizQuestions> GetById(int id);
        Task Delete(int id);
        Task Add(QuizQuestions quizQuestions);
        Task Update(QuizQuestions quizQuestions);
    }
}
