using Microsoft.EntityFrameworkCore;
using PetAdoptionMini.Data;
using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Data.Enums;
using PetAdoptionMini.Data.Validation;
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
                    PetSpeciesId = p.PetSpeciesId,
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

        public async Task<List<PetListDto>> GetByShelterIdAsync(Guid shelterId)
        {
            return await _db.Pets
                .Where(p => p.ShelterId == shelterId)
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

        public async Task<List<PetListDto>> SearchAsync(string? name,PetStatus? status,Guid? petSpeciesId,Guid? shelterId)
        {
            var query = _db.Pets.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(p => p.Name.Contains(name.Trim()));
            }

            if (status.HasValue)
            {
                query = query.Where(p => p.Status == status.Value);
            }

            if (petSpeciesId.HasValue)
            {
                query = query.Where(p => p.PetSpeciesId == petSpeciesId.Value);
            }

            if (shelterId.HasValue)
            {
                query = query.Where(p => p.ShelterId == shelterId.Value);
            }

            return await query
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

        public async Task CreateAsync(PetCreateDto petDto)
        {
            ArgumentNullException.ThrowIfNull(petDto);

            var pet = new Pet
            {
                PetId = Guid.NewGuid(),
                Name = petDto.Name,
                Age = petDto.Age,
                Description = petDto.Description,
                PetSpeciesId = petDto.PetSpeciesId,
                ShelterId = petDto.ShelterId,
                Status = PetStatus.SearchingForHome,
                AdopterId = null
            };

            ValidatePet(pet);

            await ValidatePetReferencesAsync(
                pet.PetSpeciesId,
                pet.ShelterId);

            _db.Pets.Add(pet);

            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(PetUpdateDto petDto)
        {
            ArgumentNullException.ThrowIfNull(petDto);

            var pet = await _db.Pets
                .FirstOrDefaultAsync(p => p.PetId == petDto.PetId);

            if (pet == null)
            {
                throw new KeyNotFoundException(
                    $"Животно с ID {petDto.PetId} не е намерено.");
            }

            var updatedPet = new Pet
            {
                PetId = pet.PetId,
                Name = petDto.Name,
                Age = petDto.Age,
                Description = petDto.Description,
                PetSpeciesId = petDto.PetSpeciesId,
                ShelterId = petDto.ShelterId,
                Status = pet.Status,
                AdopterId = pet.AdopterId
            };

            ValidatePet(updatedPet);

            await ValidatePetReferencesAsync(
                updatedPet.PetSpeciesId,
                updatedPet.ShelterId);

            pet.Name = updatedPet.Name;
            pet.Age = updatedPet.Age;
            pet.Description = updatedPet.Description;
            pet.PetSpeciesId = updatedPet.PetSpeciesId;
            pet.ShelterId = updatedPet.ShelterId;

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

            if (pet.Status == PetStatus.Adopted || pet.AdopterId != null)
            {
                throw new InvalidOperationException(
                    "Осиновено животно не може да бъде изтрито.");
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

            if (pet.Age < 0 || pet.Age > PetAgeLimits.MaximumAgeInMonths)
            {
                throw new ArgumentException("Възрастта трябва да бъде между 0 и 600 месеца.");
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

        private async Task ValidatePetReferencesAsync(Guid petSpeciesId, Guid shelterId)
        {
            if (petSpeciesId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Трябва да изберете порода.");
            }

            bool speciesExists = await _db.PetSpecies
                .AnyAsync(s => s.PetSpeciesId == petSpeciesId);

            if (!speciesExists)
            {
                throw new ArgumentException(
                    "Избраната порода не съществува.");
            }

            if (shelterId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Трябва да изберете приют.");
            }

            bool shelterExists = await _db.Shelters
                .AnyAsync(s => s.ShelterId == shelterId);

            if (!shelterExists)
            {
                throw new ArgumentException(
                    "Избраният приют не съществува.");
            }
        }
    }
}
