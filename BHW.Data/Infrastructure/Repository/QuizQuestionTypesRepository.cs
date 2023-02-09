using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.Repository.Interface;
using BHW.Data.Infrastructure.Repository.Interface.QuizCategory;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Repository
{
    public class QuizQuestionTypesRepository : GenericRepository<QuizQuestionTypes>, IQuizQuestionTypesRepository
    {
        public QuizQuestionTypesRepository(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
        }
    }
}
