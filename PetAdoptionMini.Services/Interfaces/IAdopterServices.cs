using PetAdoptionMini.Services.DTOs.Adopters;

namespace PetAdoptionMini.Services.Interfaces
{
    public interface IAdopterServices
    {
        Task<List<AdopterDto>> GetAllAsync();

        Task<AdopterDto?> GetByIdAsync(Guid id);

        Task CreateAsync(AdopterCreateDto adopterDto);

        Task UpdateAsync(AdopterUpdateDto adopterDto);

        Task DeleteAsync(Guid id);
    }
}
