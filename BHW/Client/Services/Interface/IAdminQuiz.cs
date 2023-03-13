using BHW.Common.DTO.AdminDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Client.Services.Interface
{
    public interface IAdminQuiz
    {
        Task<ServiceResponse<string>> SaveCreateQuiz(CreateQuizDTO data);
        Task<string> Test();
    }
}
