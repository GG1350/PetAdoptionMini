using PetAdoptionMini.Data.Enums;
using PetAdoptionMini.Services.DTOs.Pets;
using PetAdoptionMini.Services.DTOs.Shelters;
using PetAdoptionMini.Services.DTOs.Species;

namespace PetAdoptionMini.Web.ViewModels.Pets
{
    public class PetIndexViewModel
    {
        public List<PetListDto> Pets { get; set; } = new();

        public List<PetSpeciesDto> Species { get; set; } = new();

        public List<ShelterListDto> Shelters { get; set; } = new();

        public string? SearchName { get; set; }

        public PetStatus? SelectedStatus { get; set; }

        public Guid? SelectedSpeciesId { get; set; }

        public Guid? SelectedShelterId { get; set; }
    }
}
