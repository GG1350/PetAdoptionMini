using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Services.DTOs.Shelters;

namespace PetAdoptionMini.Services.Interfaces
{
    public interface IShelterServices
    {
        Task<List<ShelterListDto>> GetAllAsync();

        Task<ShelterDetailsDto?> GetByIdAsync(Guid id);

        Task CreateAsync(ShelterCreateDto shelterDto);

        Task UpdateAsync(ShelterUpdateDto shelterDto);

        Task DeleteAsync(Guid id);
    }
}
