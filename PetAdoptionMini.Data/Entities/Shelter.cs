using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Data.Entities
{
    public class Shelter
    {
        public Guid ShelterId { get; set; }
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string Settlement { get; set; } = string.Empty;
        [MaxLength(250)]
        public string? Address { get; set; }
        [Phone, MaxLength(30)]
        public string? Phone { get; set; }
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
