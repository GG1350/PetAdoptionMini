using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.DTOs.Species
{
    public class PetSpeciesDto
    {
        public Guid PetSpeciesId { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}
