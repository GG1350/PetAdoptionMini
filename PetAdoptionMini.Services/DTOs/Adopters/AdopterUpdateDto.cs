using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.DTOs.Adopters
{
    public class AdopterUpdateDto
    {
        [Required]
        public Guid AdopterId { get; set; }

        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(150, ErrorMessage = "Името не може да бъде по-дълго от 150 символа.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Имейлът е задължителен.")]
        [EmailAddress(ErrorMessage = "Въведете валиден имейл адрес.")]
        [StringLength(254, ErrorMessage = "Имейлът не може да бъде по-дълъг от 254 символа.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Въведете валиден телефонен номер.")]
        [StringLength(30, ErrorMessage = "Телефонът не може да бъде по-дълъг от 30 символа.")]
        public string? Phone { get; set; }
    }
}
