using PetAdoptionMini.Data.Validation;
using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Services.DTOs.Pets
{
    public class PetUpdateDto
    {
        [Required]
        public Guid PetId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, PetAgeLimits.MaximumAgeInMonths, ErrorMessage = "Възрастта трябва да бъде между 0 и 600 месеца.")]
        public int Age { get; set; }

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public Guid PetSpeciesId { get; set; }

        [Required]
        public Guid ShelterId { get; set; }
    }
}
