using AutoMapper;
using PetAdoptionMini.Services.DTOs.Adopters;
using PetAdoptionMini.Services.DTOs.Pets;
using PetAdoptionMini.Services.DTOs.Shelters;
using PetAdoptionMini.Services.DTOs.Species;
using PetAdoptionMini.Web.ViewModels.Adopters;
using PetAdoptionMini.Web.ViewModels.Pets;
using PetAdoptionMini.Web.ViewModels.PetSpecies;
using PetAdoptionMini.Web.ViewModels.Shelters;

namespace PetAdoptionMini.Web.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            //Pets
            CreateMap<PetDetailsDto, PetDetailsViewModel>().ForMember(dest => dest.Status,opt => opt.MapFrom(src => src.Status.ToString()));
            CreateMap<PetCreateViewModel, PetCreateDto>();
            CreateMap<PetDetailsDto, PetEditViewModel>();
            CreateMap<PetEditViewModel, PetUpdateDto>();

            //Shelters
            CreateMap<ShelterDetailsDto, ShelterDetailsViewModel>();
            CreateMap<ShelterCreateViewModel, ShelterCreateDto>();
            CreateMap<ShelterEditViewModel, ShelterUpdateDto>();
            CreateMap<ShelterDetailsDto, ShelterEditViewModel>();

            //Adopters
            CreateMap<AdopterCreateViewModel, AdopterCreateDto>();
            CreateMap<AdopterEditViewModel, AdopterUpdateDto>();
            CreateMap<AdopterDto, AdopterEditViewModel>();
            CreateMap<PetAdoptViewModel, PetAdoptDto>();

            //Species
            CreateMap<PetSpeciesCreateViewModel, PetSpeciesCreateDto>();
            CreateMap<PetSpeciesEditViewModel, PetSpeciesUpdateDto>();
            CreateMap<PetSpeciesDto, PetSpeciesEditViewModel>();
            CreateMap<PetSpeciesDto, PetSpeciesDeleteViewModel>();
        }
    }
}
