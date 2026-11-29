using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.Interfaces
{
    public interface IPetServices
    {
        Task<List<Pet>> GetAllAsync();

        Task<Pet?> GetByIdAsync(Guid id);

        Task<List<Pet>> GetByShelterIdAsync(Guid shelterId);

        Task<List<Pet>> SearchAsync(string? name,PetStatus? status,Guid? petSpeciesId,Guid? shelterId);

        Task CreateAsync(Pet pet);

        Task UpdateAsync(Pet pet);

        Task DeleteAsync(Guid id);

        Task AdoptAsync(Guid petId, Guid adopterId);
    }
}
