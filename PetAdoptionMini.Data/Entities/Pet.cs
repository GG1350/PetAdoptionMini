using PetAdoptionMini.Data.Enums;
using PetAdoptionMini.Data.Validation;
using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Data.Entities
{
    public class Pet
    {
        public Guid PetId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [Range(0, PetAgeLimits.MaximumAgeInMonths, ErrorMessage = "Възрастта трябва да бъде между 0 и 600 месеца.")]
        public int Age { get; set; }
        public string Description { get; set; } = string.Empty;
        public PetStatus Status { get; set; } = PetStatus.SearchingForHome;
        [Required]
        public Guid PetSpeciesId { get; set; }
        public PetSpecies? PetSpecies { get; set; }

        [Required]
        public Guid ShelterId { get; set; }
        public Shelter? Shelter { get; set; }
        public Guid? AdopterId { get; set; }
        public Adopter? Adopter { get; set; }
    }
}
