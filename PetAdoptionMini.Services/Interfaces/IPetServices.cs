using PetAdoptionMini.Data.Enums;
using PetAdoptionMini.Services.DTOs.Pets;

namespace PetAdoptionMini.Services.Interfaces
{
    public interface IPetServices
    {
        Task<List<PetListDto>> GetAllAsync();

        Task<PetDetailsDto?> GetByIdAsync(Guid id);

        Task<List<PetListDto>> GetByShelterIdAsync(Guid shelterId);

        Task<List<PetListDto>> SearchAsync(string? name,PetStatus? status,Guid? petSpeciesId,Guid? shelterId);

        Task CreateAsync(PetCreateDto petDto);

        Task UpdateAsync(PetUpdateDto petDto);

        Task DeleteAsync(Guid id);

        Task AdoptAsync(Guid petId, Guid adopterId);
    }
}
