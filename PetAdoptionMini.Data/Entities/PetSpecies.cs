using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace PetAdoptionMini.Data.Entities
{
    public class PetSpecies
    {
        public Guid PetSpeciesId { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
