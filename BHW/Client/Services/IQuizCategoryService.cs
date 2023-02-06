using BHW.Client.PaginationModels;
using BHW.Common.DTO.QuizCategoriesDTO;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services
{
    public interface IQuizCategoryService
    {
        Task<QuizCategories> Add(QuizCategoriesDto quizCategory);
        Task<List<QuizCategories>> GetQuizCategories(Pagination page);
    }
}
