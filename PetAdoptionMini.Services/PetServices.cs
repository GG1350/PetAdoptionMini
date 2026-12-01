using Microsoft.EntityFrameworkCore;
using PetAdoptionMini.Data;
using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Data.Enums;
using PetAdoptionMini.Services.DTOs.Pets;
using PetAdoptionMini.Services.Interfaces;

namespace PetAdoptionMini.Services
{
    public class PetServices:IPetServices
    {
        private readonly PetAdoptionMiniDbContext _db;

        public PetServices(PetAdoptionMiniDbContext db)
        {
            _db = db;
        }

        public async Task<List<PetListDto>> GetAllAsync()
        {
            return await _db.Pets
                .Select(p => new PetListDto
                {
                    PetId = p.PetId,
                    Name = p.Name,
                    SpeciesName = p.PetSpecies!.Name,
                    Age = p.Age,
                    Status = p.Status,
                    ShelterName = p.Shelter!.Name
                })
                .ToListAsync();
        }

        public async Task<PetDetailsDto?> GetByIdAsync(Guid id)
        {
            return await _db.Pets
                .Where(p => p.PetId == id)
                .Select(p => new PetDetailsDto
                {
                    PetId = p.PetId,
                    Name = p.Name,
                    SpeciesName = p.PetSpecies!.Name,
                    Age = p.Age,
                    Description = p.Description,
                    Status = p.Status,
                    ShelterId = p.ShelterId,
                    ShelterName = p.Shelter!.Name,
                    ShelterSettlement = p.Shelter!.Settlement,
                    AdopterId = p.AdopterId,
                    AdopterName = p.Adopter != null
                        ? p.Adopter.Name
                        : null
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<Pet>> GetByShelterIdAsync(Guid shelterId)
        {
            return await _db.Pets
                .AsNoTracking()
                .Include(p => p.PetSpecies)
                .Include(p => p.Shelter)
                .Where(p => p.ShelterId == shelterId)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<List<Pet>> SearchAsync(
            string? name,
            PetStatus? status,
            Guid? petSpeciesId,
            Guid? shelterId)
        {
            var query = _db.Pets
                .AsNoTracking()
                .Include(p => p.PetSpecies)
                .Include(p => p.Shelter)
                .Include(p => p.Adopter)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                string searchName = name.Trim();

                query = query.Where(p =>
                    p.Name.Contains(searchName));
            }

            if (status.HasValue)
            {
                query = query.Where(p =>
                    p.Status == status.Value);
            }

            if (petSpeciesId.HasValue)
            {
                query = query.Where(p =>
                    p.PetSpeciesId == petSpeciesId.Value);
            }

            if (shelterId.HasValue)
            {
                query = query.Where(p =>
                    p.ShelterId == shelterId.Value);
            }

            return await query
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task CreateAsync(Pet pet)
        {
            if (pet == null)
            {
                throw new ArgumentNullException(nameof(pet));
            }

            ValidatePet(pet);

            bool speciesExists = await _db.PetSpecies
                .AnyAsync(s => s.PetSpeciesId == pet.PetSpeciesId);

            if (!speciesExists)
            {
                throw new InvalidOperationException(
                    "Избраната порода не съществува.");
            }

            bool shelterExists = await _db.Shelters
                .AnyAsync(s => s.ShelterId == pet.ShelterId);

            if (!shelterExists)
            {
                throw new InvalidOperationException(
                    "Избраният приют не съществува.");
            }

            pet.PetId = Guid.NewGuid();

            pet.Status = PetStatus.SearchingForHome;
            pet.AdopterId = null;
            pet.Adopter = null;

            pet.Name = pet.Name.Trim();

            _db.Pets.Add(pet);

            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Pet pet)
        {
            if (pet == null)
            {
                throw new ArgumentNullException(nameof(pet));
            }

            ValidatePet(pet);

            var existingPet = await _db.Pets
                .FirstOrDefaultAsync(p => p.PetId == pet.PetId);

            if (existingPet == null)
            {
                throw new InvalidOperationException(
                    "Животното не е намерено.");
            }

            bool speciesExists = await _db.PetSpecies
                .AnyAsync(s => s.PetSpeciesId == pet.PetSpeciesId);

            if (!speciesExists)
            {
                throw new InvalidOperationException(
                    "Избраната порода не съществува.");
            }

            bool shelterExists = await _db.Shelters
                .AnyAsync(s => s.ShelterId == pet.ShelterId);

            if (!shelterExists)
            {
                throw new InvalidOperationException(
                    "Избраният приют не съществува.");
            }

            existingPet.Name = pet.Name.Trim();
            existingPet.Age = pet.Age;
            existingPet.Description = pet.Description;
            existingPet.PetSpeciesId = pet.PetSpeciesId;
            existingPet.ShelterId = pet.ShelterId;

            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var pet = await _db.Pets
                .FirstOrDefaultAsync(p => p.PetId == id);

            if (pet == null)
            {
                throw new InvalidOperationException(
                    "Животното не е намерено.");
            }

            _db.Pets.Remove(pet);

            await _db.SaveChangesAsync();
        }

        public async Task AdoptAsync(Guid petId, Guid adopterId)
        {
            bool adopterExists = await _db.Adopters
                .AnyAsync(a => a.AdopterId == adopterId);

            if (!adopterExists)
            {
                throw new InvalidOperationException(
                    "Избраният кандидат за осиновяване не съществува.");
            }

            int affectedRows = await _db.Pets
                .Where(p =>
                    p.PetId == petId &&
                    p.Status == PetStatus.SearchingForHome &&
                    p.AdopterId == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        p => p.Status,
                        PetStatus.Adopted)
                    .SetProperty(
                        p => p.AdopterId,
                        adopterId));

            if (affectedRows == 0)
            {
                throw new InvalidOperationException(
                    "Животното не е намерено или вече е осиновено.");
            }
        }

        private static void ValidatePet(Pet pet)
        {
            if (string.IsNullOrWhiteSpace(pet.Name))
            {
                throw new ArgumentException(
                    "Името на животното е задължително.");
            }

            if (pet.Age < 0)
            {
                throw new ArgumentException(
                    "Възрастта не може да бъде отрицателна.");
            }

            if (pet.PetSpeciesId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Трябва да изберете порода.");
            }

            if (pet.ShelterId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Трябва да изберете приют.");
            }
            if (pet.Description?.Length > 2000)
            {
                throw new ArgumentException(
                    "Описанието не може да надвишава 2000 символа.");
            }
        }
    }
}
