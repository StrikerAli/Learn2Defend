using BHW.Common.ResponseModel;
using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Repository
{
    public class UserRepository : GenericRepository<SystemUsers>, IUserRepository
    {
        
        
        public static RefreshToken? Token;

        public UserRepository(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
        }

        private ApplicationDbContext _appContext => (ApplicationDbContext)_context;

        public bool CreateRefreshToken(RefreshToken refreshToken)
        {
            // Save Data into Database....
            Token = refreshToken;
            return true;
        }

        public RefreshToken GetRefreshToken(string? token)
        {
            // Get Data from Database....
            if (Token != null)
            {
                if (Token.Token == token)
                {
                    return Token;
                }
                else
                {
                    return new RefreshToken();
                }
            }
            else
            {
                return new RefreshToken();
            }
        }
    }
}

