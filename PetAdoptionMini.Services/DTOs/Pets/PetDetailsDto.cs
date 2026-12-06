using PetAdoptionMini.Data.Enums;

namespace PetAdoptionMini.Services.DTOs.Pets
{
    public class PetDetailsDto
    {
        public Guid PetId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string SpeciesName { get; set; } = string.Empty;

        public Guid PetSpeciesId { get; set; }

        public int Age { get; set; }

        public string Description { get; set; } = string.Empty;

        public PetStatus Status { get; set; }

        public Guid ShelterId { get; set; }

        public string ShelterName { get; set; } = string.Empty;

        public string ShelterSettlement { get; set; } = string.Empty;

        public Guid? AdopterId { get; set; }

        public string? AdopterName { get; set; }
    }
}
