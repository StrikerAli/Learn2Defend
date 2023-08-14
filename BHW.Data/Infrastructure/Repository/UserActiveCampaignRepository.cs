using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.Repository
{
    public class UserActiveCampaignRepository : GenericRepository<UserActiveCampaign>, IUserActiveCampaignRepository
    {
        public UserActiveCampaignRepository(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) :
            base(context, configuration, httpContextAccessor)
        {
            
        }
    }
}
