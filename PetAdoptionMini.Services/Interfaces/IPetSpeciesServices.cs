using PetAdoptionMini.Services.DTOs.Species;

namespace PetAdoptionMini.Services.Interfaces
{
    public interface IPetSpeciesServices
    {
        Task<List<PetSpeciesDto>> GetAllAsync();

        Task<PetSpeciesDto?> GetByIdAsync(Guid id);

        Task CreateAsync(PetSpeciesCreateDto speciesDto);

        Task UpdateAsync(PetSpeciesUpdateDto speciesDto);

        Task DeleteAsync(Guid id);
    }
}
