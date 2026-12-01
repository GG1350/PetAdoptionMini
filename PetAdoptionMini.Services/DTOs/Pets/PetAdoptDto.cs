using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.DTOs.Pets
{
    public class PetAdoptDto
    {
        [Required]
        public Guid AdopterId { get; set; }
    }
}
