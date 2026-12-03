namespace PetAdoptionMini.Web.ViewModels.Pets
{
    public class PetDetailsViewModel
    {
        public Guid PetId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string SpeciesName { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string ShelterName { get; set; } = string.Empty;

        public string ShelterSettlement { get; set; } = string.Empty;

        public string? AdopterName { get; set; }
    }
}
