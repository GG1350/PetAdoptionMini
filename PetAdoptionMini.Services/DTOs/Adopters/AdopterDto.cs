namespace PetAdoptionMini.Services.DTOs.Adopters
{
    public class AdopterDto
    {
        public Guid AdopterId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}
