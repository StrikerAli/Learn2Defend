using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.ResponseModel;

namespace BHW.Client.Services.Interface
{
    public interface IPhishingServices
    {
        Task<ServiceResponse<string>> SavePhishingCategory(PhishingCategoryDTO categoryDTO);
        Task<ServiceResponse<string>> UpdatePhishingCategory(PhishingCategoryDTO categoryDTO);
        Task<ServiceResponse<string>> DeletePhishingCategory(int Id);
        Task<List<PhishingCategoryDTO>> GetPhishingCategoryList();
    }
}
