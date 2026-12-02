namespace PetAdoptionMini.Services.DTOs.Shelters
{
    public class ShelterDetailsDto
    {
        public Guid ShelterId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Settlement { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Phone { get; set; }

        public int PetsCount { get; set; }
    }
}
