using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Services.DTOs.Species
{
    public class PetSpeciesCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
