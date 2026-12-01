using PetAdoptionMini.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.DTOs.Pets
{
    public class PetListDto
    {
        public Guid PetId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string SpeciesName { get; set; } = string.Empty;

        public int Age { get; set; }

        public PetStatus Status { get; set; }

        public string ShelterName { get; set; } = string.Empty;
    }
}
