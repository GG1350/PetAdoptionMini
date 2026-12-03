using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Web.ViewModels.Shelters
{
    public class ShelterEditViewModel
    {
        [Required]
        public Guid ShelterId { get; set; }

        [Required(ErrorMessage = "Името на приюта е задължително.")]
        [StringLength(150, ErrorMessage = "Името не може да бъде по-дълго от 150 символа.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Населеното място е задължително.")]
        [StringLength(100, ErrorMessage = "Населеното място не може да бъде по-дълго от 100 символа.")]
        public string Settlement { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Адресът не може да бъде по-дълъг от 250 символа.")]
        public string? Address { get; set; }

        [Phone(ErrorMessage = "Въведете валиден телефонен номер.")]
        [StringLength(30, ErrorMessage = "Телефонът не може да бъде по-дълъг от 30 символа.")]
        public string? Phone { get; set; }
    }
}
