using Microsoft.EntityFrameworkCore;
using PetAdoptionMini.Data;
using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Services.DTOs.Shelters;
using PetAdoptionMini.Services.Interfaces;

namespace PetAdoptionMini.Services
{
    public class ShelterServices:IShelterServices
    {
        private readonly PetAdoptionMiniDbContext _db;

        public ShelterServices(PetAdoptionMiniDbContext db)
        {
            _db = db;
        }

        public async Task<List<ShelterListDto>> GetAllAsync()
        {
            return await _db.Shelters
                .Select(s => new ShelterListDto
                {
                    ShelterId = s.ShelterId,
                    Name = s.Name,
                    Settlement = s.Settlement,
                    Address = s.Address,
                    Phone = s.Phone,
                    PetsCount = s.Pets.Count()
                })
                .ToListAsync();
        }

        public async Task<ShelterDetailsDto?> GetByIdAsync(Guid id)
        {
            return await _db.Shelters
                .Where(s => s.ShelterId == id)
                .Select(s => new ShelterDetailsDto
                {
                    ShelterId = s.ShelterId,
                    Name = s.Name,
                    Settlement = s.Settlement,
                    Address = s.Address,
                    Phone = s.Phone,
                    PetsCount = s.Pets.Count()
                })
                .FirstOrDefaultAsync();
        }

        public async Task CreateAsync(ShelterCreateDto shelterDto)
        {
            ArgumentNullException.ThrowIfNull(shelterDto);

            var name = shelterDto.Name?.Trim();
            var settlement = shelterDto.Settlement?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Името на приюта е задължително.");
            }

            if (name.Length > 150)
            {
                throw new ArgumentException("Името на приюта не може да надвишава 150 символа.");
            }

            if (string.IsNullOrWhiteSpace(settlement))
            {
                throw new ArgumentException("Населеното място е задължително.");
            }

            if (settlement.Length > 100)
            {
                throw new ArgumentException("Населеното място не може да надвишава 100 символа.");
            }

            var shelter = new Shelter
            {
                ShelterId = Guid.NewGuid(),
                Name = name,
                Settlement = settlement,
                Address = shelterDto.Address?.Trim(),
                Phone = shelterDto.Phone?.Trim()
            };

            _db.Shelters.Add(shelter);

            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(ShelterUpdateDto shelterDto)
        {
            ArgumentNullException.ThrowIfNull(shelterDto);

            var name = shelterDto.Name?.Trim();
            var settlement = shelterDto.Settlement?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Името на приюта е задължително.");
            }

            if (name.Length > 150)
            {
                throw new ArgumentException("Името на приюта не може да надвишава 150 символа.");
            }

            if (string.IsNullOrWhiteSpace(settlement))
            {
                throw new ArgumentException("Населеното място е задължително.");
            }

            if (settlement.Length > 100)
            {
                throw new ArgumentException("Населеното място не може да надвишава 100 символа.");
            }

            var shelter = await _db.Shelters
                .FirstOrDefaultAsync(s => s.ShelterId == shelterDto.ShelterId);

            if (shelter == null)
            {
                throw new KeyNotFoundException(
                    $"Приют с идентификатор {shelterDto.ShelterId} не беше намерен.");
            }

            shelter.Name = name;
            shelter.Settlement = settlement;
            shelter.Address = shelterDto.Address?.Trim();
            shelter.Phone = shelterDto.Phone?.Trim();

            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var shelter = await _db.Shelters
                .FirstOrDefaultAsync(s => s.ShelterId == id);

            if (shelter == null)
            {
                throw new InvalidOperationException(
                    "Приютът не е намерен.");
            }

            bool hasPets = await _db.Pets
                .AnyAsync(p => p.ShelterId == id);

            if (hasPets)
            {
                throw new InvalidOperationException(
                    "Приютът не може да бъде изтрит, защото има регистрирани животни.");
            }

            _db.Shelters.Remove(shelter);

            await _db.SaveChangesAsync();
        }
    }
}
