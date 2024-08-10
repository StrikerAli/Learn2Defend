using BHW.Common.DTO.AuthDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface IAuthServices
    {
        Task<ServiceResponse<string>> Login(LoginDTO req);
        Task<ServiceResponse<string>> CheckEmail(string email);

        Task Logout();
    }
}
                                              