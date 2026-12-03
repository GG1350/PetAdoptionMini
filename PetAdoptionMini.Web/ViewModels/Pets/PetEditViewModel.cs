using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Web.ViewModels.Pets
{
    public class PetEditViewModel
    {
        [Required]
        public Guid PetId { get; set; }

        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(100, ErrorMessage = "Името не може да бъде по-дълго от 100 символа.")]
        public string Name { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Възрастта не може да бъде отрицателна.")]
        public int Age { get; set; }

        [StringLength(2000, ErrorMessage = "Описанието не може да бъде по-дълго от 2000 символа.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Изборът на порода е задължителен.")]
        public Guid PetSpeciesId { get; set; }

        [Required(ErrorMessage = "Изборът на приют е задължителен.")]
        public Guid ShelterId { get; set; }

        public IEnumerable<SelectListItem> Species { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Shelters { get; set; }
            = new List<SelectListItem>();
    }
}
