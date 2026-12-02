using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Services.DTOs.Adopters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
