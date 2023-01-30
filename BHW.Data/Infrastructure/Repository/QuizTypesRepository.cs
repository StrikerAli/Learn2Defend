using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace BHW.Data.Infrastructure.Repository
{
    public class QuizTypeRepository : GenericRepository<QuizQuestionTypes>, IQuizTypeRepository
    {
        public QuizTypeRepository(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
        }
    }
}