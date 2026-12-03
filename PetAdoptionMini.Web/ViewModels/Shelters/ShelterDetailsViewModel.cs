using PetAdoptionMini.Services.DTOs.Pets;

namespace PetAdoptionMini.Web.ViewModels.Shelters
{
    public class ShelterDetailsViewModel
    {
        public Guid ShelterId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Settlement { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Phone { get; set; }

        public int PetsCount { get; set; }

        public List<PetListDto> Pets { get; set; } = new();
    }
}
