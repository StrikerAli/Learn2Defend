using BHW.Data.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Repository.Interface
{
    public interface IUserRepository : IGenericRepository<SystemUsers>
    {
        RefreshToken GetRefreshToken(string? token);
        bool CreateRefreshToken(RefreshToken refreshToken);
    }
}
