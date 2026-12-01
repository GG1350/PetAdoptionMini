using Microsoft.EntityFrameworkCore;
using PetAdoptionMini.Data;
using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Services.DTOs.Species;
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

        public async Task<List<PetSpeciesDto>> GetAllAsync()
        {
            return await _db.PetSpecies
                .Select(s => new PetSpeciesDto
                {
                    PetSpeciesId = s.PetSpeciesId,
                    Name = s.Name
                })
                .ToListAsync();
        }

        public async Task<PetSpeciesDto?> GetByIdAsync(Guid id)
        {
            return await _db.PetSpecies
                .Where(s => s.PetSpeciesId == id)
                .Select(s => new PetSpeciesDto
                {
                    PetSpeciesId = s.PetSpeciesId,
                    Name = s.Name
                })
                .FirstOrDefaultAsync();
        }

        public async Task CreateAsync(PetSpeciesCreateDto speciesDto)
        {
            ArgumentNullException.ThrowIfNull(speciesDto);

            var name = speciesDto.Name?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Име на порода е задължително.");
            }

            if (name.Length > 100)
            {
                throw new ArgumentException("Името на породата не може да надвишава 100 символа.");
            }

            var exists = await _db.PetSpecies
                .AnyAsync(s => s.Name == name);

            if (exists)
            {
                throw new InvalidOperationException(
                    "Порода с това име вече съществува.");
            }

            var species = new PetSpecies
            {
                PetSpeciesId = Guid.NewGuid(),
                Name = name
            };

            _db.PetSpecies.Add(species);

            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(PetSpeciesUpdateDto speciesDto)
        {
            ArgumentNullException.ThrowIfNull(speciesDto);

            var name = speciesDto.Name?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Име на порода е задължително.");
            }

            if (name.Length > 100)
            {
                throw new ArgumentException("Името на породата не може да надвишава 100 символа.");
            }

            var species = await _db.PetSpecies
                .FirstOrDefaultAsync(s => s.PetSpeciesId == speciesDto.PetSpeciesId);

            if (species == null)
            {
                throw new KeyNotFoundException(
                    $"Порода с ID {speciesDto.PetSpeciesId} не е намерена.");
            }

            var nameExists = await _db.PetSpecies
                .AnyAsync(s => s.PetSpeciesId != speciesDto.PetSpeciesId
                            && s.Name == name);

            if (nameExists)
            {
                throw new InvalidOperationException(
                    "Порода с това име вече съществува.");
            }

            species.Name = name;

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
