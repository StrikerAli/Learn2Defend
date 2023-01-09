using BHW.Data.Infrastructure.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.UnitOfWork.Interface
{
    public interface IUnitOfWork
    {
        IAuthRepository AuthRepository { get; }
        
        IQuizRepository QuizRepository { get; }
        IQuizAnswersRepository QuizAnswersRepository { get; }
        IQuizQuestionRepository QuizQuestionRepository { get; }
        Task Save();
        Task<int> SaveChanges();
    }
}

