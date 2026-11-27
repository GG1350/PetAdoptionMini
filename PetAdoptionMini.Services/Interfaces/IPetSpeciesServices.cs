using PetAdoptionMini.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.Interfaces
{
    public interface IPetSpeciesServices
    {
        Task<List<PetSpecies>> GetAllAsync();

        Task<PetSpecies?> GetByIdAsync(Guid id);

        Task CreateAsync(PetSpecies petSpecies);

        Task UpdateAsync(PetSpecies petSpecies);

        Task DeleteAsync(Guid id);
    }
}
