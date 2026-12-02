using System;
using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Services.DTOs.Shelters
{
    public class ShelterCreateDto
    {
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
