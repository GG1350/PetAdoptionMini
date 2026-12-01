using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Data.Enums;
using PetAdoptionMini.Services.DTOs.Pets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.Interfaces
{
    public interface IPetServices
    {
        Task<List<PetListDto>> GetAllAsync();

        Task<PetDetailsDto?> GetByIdAsync(Guid id);

        Task<List<Pet>> GetByShelterIdAsync(Guid shelterId);

        Task<List<Pet>> SearchAsync(string? name,PetStatus? status,Guid? petSpeciesId,Guid? shelterId);

        Task CreateAsync(PetCreateDto petDto);

        Task UpdateAsync(PetUpdateDto petDto);

        Task DeleteAsync(Guid id);

        Task AdoptAsync(Guid petId, Guid adopterId);
    }
}
