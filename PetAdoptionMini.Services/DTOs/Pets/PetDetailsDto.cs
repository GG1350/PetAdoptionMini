using PetAdoptionMini.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.DTOs.Pets
{
    public class PetDetailsDto
    {
        public Guid PetId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string SpeciesName { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Description { get; set; } = string.Empty;

        public PetStatus Status { get; set; }

        public Guid ShelterId { get; set; }

        public string ShelterName { get; set; } = string.Empty;

        public string ShelterSettlement { get; set; } = string.Empty;

        public Guid? AdopterId { get; set; }

        public string? AdopterName { get; set; }
    }
}
