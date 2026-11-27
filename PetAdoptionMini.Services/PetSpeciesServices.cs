using Microsoft.EntityFrameworkCore;
using PetAdoptionMini.Data;
using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Services.Interfaces;

namespace PetAdoptionMini.Services
{
    public class PetSpeciesServices : IPetSpeciesServices
    {
        private readonly PetAdoptionMiniDbContext _db;

        public PetSpeciesServices(PetAdoptionMiniDbContext db)
        {
            _db = db;
        }

        public async Task<List<PetSpecies>> GetAllAsync()
        {
            return await _db.PetSpecies
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<PetSpecies?> GetByIdAsync(Guid id)
        {
            return await _db.PetSpecies
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.PetSpeciesId == id);
        }

        public async Task CreateAsync(PetSpecies petSpecies)
        {
            if (string.IsNullOrWhiteSpace(petSpecies.Name))
            {
                throw new ArgumentException(
                    "Породата е задължителна.");
            }

            petSpecies.Name = petSpecies.Name.Trim();

            bool exists = await _db.PetSpecies
                .AnyAsync(s => s.Name == petSpecies.Name);

            if (exists)
            {
                throw new InvalidOperationException(
                    "Тази порода вече съществува.");
            }

            petSpecies.PetSpeciesId = Guid.NewGuid();

            _db.PetSpecies.Add(petSpecies);

            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(PetSpecies petSpecies)
        {
            if (string.IsNullOrWhiteSpace(petSpecies.Name))
            {
                throw new ArgumentException(
                    "Породата е задължителна.");
            }

            string newName = petSpecies.Name.Trim();

            var existingSpecies = await _db.PetSpecies
                .FirstOrDefaultAsync(
                    s => s.PetSpeciesId == petSpecies.PetSpeciesId);

            if (existingSpecies == null)
            {
                throw new InvalidOperationException(
                    "Породата не е намерена.");
            }

            bool nameExists = await _db.PetSpecies
                .AnyAsync(s =>
                    s.Name == newName &&
                    s.PetSpeciesId != petSpecies.PetSpeciesId);

            if (nameExists)
            {
                throw new InvalidOperationException(
                    "Тази порода вече съществува.");
            }

            existingSpecies.Name = newName;

            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var petSpecies = await _db.PetSpecies
                .FirstOrDefaultAsync(s => s.PetSpeciesId == id);

            if (petSpecies == null)
            {
                throw new InvalidOperationException(
                    "Породата не е намерена.");
            }

            bool hasPets = await _db.Pets
                .AnyAsync(p => p.PetSpeciesId == id);

            if (hasPets)
            {
                throw new InvalidOperationException(
                    "Породата не може да бъде изтрита, защото има свързани животни.");
            }

            _db.PetSpecies.Remove(petSpecies);

            await _db.SaveChangesAsync();
        }
    }
}
