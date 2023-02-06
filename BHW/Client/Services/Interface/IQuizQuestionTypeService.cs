using BHW.Client.PaginationModels;
using BHW.Common.DTO.QuizCategoriesDTO;
using BHW.Common.DTO.QuizDTO;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services
{
    public interface IQuizQuestionTypeService
    {
        Task<QuizQuestionTypes> Add(QuizQuestionDTO quizQuestionDTO);
        Task<List<QuizQuestionTypes>> GetQuizQuestionTypes(Pagination page);
    }
}