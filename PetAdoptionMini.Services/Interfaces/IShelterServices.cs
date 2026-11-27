using PetAdoptionMini.Data.Entities;

namespace PetAdoptionMini.Services.Interfaces
{
    public interface IShelterServices
    {
        Task<List<Shelter>> GetAllAsync();

        Task<Shelter?> GetByIdAsync(Guid id);

        Task CreateAsync(Shelter shelter);

        Task UpdateAsync(Shelter shelter);

        Task DeleteAsync(Guid id);
    }
}
