using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Services.DTOs.Species
{
    public class PetSpeciesUpdateDto
    {
        [Required]
        public Guid PetSpeciesId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
