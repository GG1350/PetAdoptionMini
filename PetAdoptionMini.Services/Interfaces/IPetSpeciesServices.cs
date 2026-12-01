using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Services.DTOs.Species;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
