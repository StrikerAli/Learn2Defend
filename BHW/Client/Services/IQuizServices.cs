using BHW.Client.PaginationModels;
using BHW.Common.DTO.QuizCategoriesDTO;
using BHW.Common.DTO.QuizDTO;
using BHW.Common.ResponseModel;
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
        Task<ServiceResponse<string>> AddQuiz(QuizDTO args);
        Task<Quiz> UpdateQuiz(QuizDTO args, Int64 id);
        Task<QuizCategories> Add(QuizCategoriesDto quizCategory);
        Task<QuizQuestionTypes> AddQuizType(QuizTypeDto quizCategory);
        Task<List<QuizCategories>> GetAllQuizCategories(string input);
        Task<List<QuizQuestionTypes>> GetAllQuizTypes(string input);
        Task<ServiceResponse<string>> UpdateQuizQuestions(QuizQuestionDTO quizQuestion);
        Task<ServiceResponse<string>> DeleteQuizById(int id);
    }
}
