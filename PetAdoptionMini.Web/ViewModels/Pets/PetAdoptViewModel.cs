using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Web.ViewModels.Pets
{
    public class PetAdoptViewModel
    {
        [Required]
        public Guid PetId { get; set; }

        [Required(ErrorMessage = "Изборът на осиновител е задължителен.")]
        public Guid AdopterId { get; set; }

        public IEnumerable<SelectListItem> Adopters { get; set; } = new List<SelectListItem>();
    }
}
