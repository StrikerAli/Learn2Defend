using BHW.Common.DTO.AdminDTO;
using BHW.Common.ResponseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Repository.Interface
{
    public interface IAdminRepositrory : IGenericRepository<CreateQuiz>
    {
      Task<ServiceResponse<string>> SaveCreateQuiz(CreateQuiz data);
    }
}
