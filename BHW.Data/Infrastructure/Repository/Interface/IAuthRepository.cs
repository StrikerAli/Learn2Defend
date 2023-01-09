using BHW.Common.DTO.AuthDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Repository.Interface
{
    public interface IAuthRepository : IGenericRepository<SystemUsers>
    {
        Task<ServiceResponse<int>> Register(SystemUsers user, string password);
        Task<ServiceResponse<SystemUsers>> AddSystemUser(RegisterDTO request);
        Task<bool> UserExists(string email);
        Task<ServiceResponse<string>> Login(string email, string password);
        Task<ServiceResponse<bool>> ChangePassword(int userId, string newPassword);
        
        Task<SystemUsers> GetUserByEmail(string email);
    }
}
