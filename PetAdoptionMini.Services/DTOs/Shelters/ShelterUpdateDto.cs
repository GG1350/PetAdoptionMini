using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.DTOs.Shelters
{
    public class ShelterUpdateDto
    {
        [Required]
        public Guid ShelterId { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Settlement { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        [Phone]
        [StringLength(30)]
        public string? Phone { get; set; }
    }
}
