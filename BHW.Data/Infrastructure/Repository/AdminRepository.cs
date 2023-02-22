using BHW.Common.DTO.AdminDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Repository
{
    public class AdminRepository : IAdminRepositrory 
    {
        public AdminRepository()
        {

        }
        public Task<ServiceResponse<string>> SaveCreateQuiz(CreateQuiz data)
        {
           
        }
    }
}
