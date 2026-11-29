using PetAdoptionMini.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetAdoptionMini.Services.Interfaces
{
    public interface IAdopterServices
    {
        Task<List<Adopter>> GetAllAsync();

        Task<Adopter?> GetByIdAsync(Guid id);

        Task CreateAsync(Adopter adopter);

        Task UpdateAsync(Adopter adopter);

        Task DeleteAsync(Guid id);
    }
}
