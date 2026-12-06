using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Web.ViewModels.PetSpecies
{
    public class PetSpeciesEditViewModel
    {
        [Required]
        public Guid PetSpeciesId { get; set; }

        [Required(ErrorMessage = "Името на породата е задължително.")]
        [StringLength(100, ErrorMessage = "Името на породата не може да бъде по-дълго от 100 символа.")]
        public string Name { get; set; } = string.Empty;

    }
}
