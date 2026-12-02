using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Services.DTOs.Pets
{
    public class PetAdoptDto
    {
        [Required]
        public Guid AdopterId { get; set; }
    }
}
