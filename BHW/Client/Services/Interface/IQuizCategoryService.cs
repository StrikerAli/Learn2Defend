using BHW.Client.PaginationModels;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface IQuizCategoryService
    {

        QuizCategories QuizCategory { get; }
        Task Initialize();
        Task<List<QuizCategories>> Get(Pagination page);
        Task<QuizCategories> GetById(int id);
        Task Delete(int id);
        Task Add(QuizCategories quizCategory);
        Task Update(QuizCategories quizCategory);
    }
}
