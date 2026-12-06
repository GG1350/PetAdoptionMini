using PetAdoptionMini.Services.DTOs.Adopters;

namespace PetAdoptionMini.Web.ViewModels.Adopters
{
    public class AdopterIndexViewModel
    {
        public List<AdopterDto> Adopters { get; set; } = new();
    }
}
