using PetAdoptionMini.Services.DTOs.Species;

namespace PetAdoptionMini.Web.ViewModels.PetSpecies
{
    public class PetSpeciesIndexViewModel
    {
        public List<PetSpeciesDto> Species { get; set; } = new();
    }
}
