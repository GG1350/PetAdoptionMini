using PetAdoptionMini.Data.Enums;

namespace PetAdoptionMini.Services.DTOs.Pets
{
    public class PetListDto
    {
        public Guid PetId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string SpeciesName { get; set; } = string.Empty;

        public int Age { get; set; }

        public PetStatus Status { get; set; }

        public string ShelterName { get; set; } = string.Empty;
    }
}
