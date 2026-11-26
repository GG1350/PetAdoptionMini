using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Data.Entities
{
    public class Adopter
    {
        public Guid AdopterId { get; set; }
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress, MaxLength(254)]
        public string Email { get; set; } = string.Empty;
        [Phone, MaxLength(30)]
        public string? Phone { get; set; }
        public ICollection<Pet> AdoptedPets { get; set; } = new List<Pet>();
    }
}
