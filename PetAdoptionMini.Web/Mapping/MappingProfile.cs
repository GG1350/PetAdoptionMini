using AutoMapper;
using PetAdoptionMini.Services.DTOs.Adopters;
using PetAdoptionMini.Services.DTOs.Pets;
using PetAdoptionMini.Services.DTOs.Shelters;
using PetAdoptionMini.Services.DTOs.Species;
using PetAdoptionMini.Web.ViewModels.Pets;

namespace PetAdoptionMini.Web.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<PetDetailsDto, PetDetailsViewModel>().ForMember(dest => dest.Status,opt => opt.MapFrom(src => src.Status.ToString()));
            CreateMap<PetCreateViewModel, PetCreateDto>();
            CreateMap<PetDetailsDto, PetEditViewModel>();
        }
    }
}
