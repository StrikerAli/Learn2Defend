using BHW.Common.AdminModels;
using BHW.Data.Context;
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
    public class EmailDeliveryStatusRepository    : GenericRepository<DeliveryStatus>, IEmailDeliveryStatusRepository
    {
        public EmailDeliveryStatusRepository(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) :
            base(context, configuration, httpContextAccessor)
        {
                
        }
    }
}
