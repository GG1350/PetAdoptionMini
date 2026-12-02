using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.DTOs.Shelters
{
    public class ShelterListDto
    {
        public Guid ShelterId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Settlement { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public int PetsCount { get; set; }
    }
}
