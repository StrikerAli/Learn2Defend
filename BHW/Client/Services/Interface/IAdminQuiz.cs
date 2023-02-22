using BHW.Common.DTO.AdminDTO;
using BHW.Common.ResponseModel;

namespace BHW.Client.Services.Interface
{
    public interface IAdminQuiz
    {
        Task<ServiceResponse<string>> SaveCreateQuiz(CreateQuiz data);
    }
}
