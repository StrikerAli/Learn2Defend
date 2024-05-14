using AutoMapper;
using BHW.Client.Components.PhishingComponents;
using BHW.Common.DTO.PhishingDTO;
using BHW.Common.DTO.TrainingDTO;
using BHW.Data.Infrastructure.Entities;

namespace BHW.Server.Mappers
{
    public class MapperServices  : Profile
    {
        public MapperServices()
        {
            CreateMap<PhishingCampaignDTO, PhishingCampaign>();
            CreateMap<PhishingCampaign, PhishingCampaignDTO>();
            CreateMap<PhishingCampaign, PhishingCampaignTableDTO>();
            CreateMap<TrainingCategory, TrainingCategoryDTO>();
            CreateMap<TrainingCategoryDTO, TrainingCategory>();
        }
    }
}
