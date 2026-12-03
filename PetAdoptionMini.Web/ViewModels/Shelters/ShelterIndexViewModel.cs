using PetAdoptionMini.Services.DTOs.Shelters;

namespace PetAdoptionMini.Web.ViewModels.Shelters
{
    public class ShelterIndexViewModel
    {
        public List<ShelterListDto> Shelters { get; set; } = new();
    }
}
