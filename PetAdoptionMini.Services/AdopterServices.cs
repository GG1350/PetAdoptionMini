using Microsoft.EntityFrameworkCore;
using PetAdoptionMini.Data;
using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Services.DTOs.Adopters;
using PetAdoptionMini.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace PetAdoptionMini.Services
{
    public class AdopterServices:IAdopterServices
    {
        private readonly PetAdoptionMiniDbContext _db;

        public AdopterServices(PetAdoptionMiniDbContext db)
        {
            _db = db;
        }

        public async Task<List<AdopterDto>> GetAllAsync()
        {
            return await _db.Adopters
                .Select(a => new AdopterDto
                {
                    AdopterId = a.AdopterId,
                    Name = a.Name,
                    Email = a.Email,
                    Phone = a.Phone
                })
                .ToListAsync();
        }

        public async Task<AdopterDto?> GetByIdAsync(Guid id)
        {
            return await _db.Adopters
                .Where(a => a.AdopterId == id)
                .Select(a => new AdopterDto
                {
                    AdopterId = a.AdopterId,
                    Name = a.Name,
                    Email = a.Email,
                    Phone = a.Phone
                })
                .FirstOrDefaultAsync();
        }

        public async Task CreateAsync(AdopterCreateDto adopterDto)
        {
            if (string.IsNullOrWhiteSpace(adopterDto.Name))
                throw new ArgumentException("Името на осиновителя е задължително.");

            if (string.IsNullOrWhiteSpace(adopterDto.Email))
                throw new ArgumentException("Имейлът на осиновителя е задължителен.");

            string email = adopterDto.Email.Trim();

            bool emailExists = await _db.Adopters
                .AnyAsync(a => a.Email == email);

            if (emailExists)
                throw new InvalidOperationException("Осиновител с този имейл вече съществува.");

            var adopter = new Adopter
            {
                AdopterId = Guid.NewGuid(),
                Name = adopterDto.Name.Trim(),
                Email = email,
                Phone = string.IsNullOrWhiteSpace(adopterDto.Phone)
                    ? null
                    : adopterDto.Phone.Trim()
            };

            _db.Adopters.Add(adopter);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(AdopterUpdateDto adopterDto)
        {
            if (string.IsNullOrWhiteSpace(adopterDto.Name))
                throw new ArgumentException("Името на осиновителя е задължително.");

            if (string.IsNullOrWhiteSpace(adopterDto.Email))
                throw new ArgumentException("Имейлът на осиновителя е задължителен.");

            string email = adopterDto.Email.Trim();

            var adopter = await _db.Adopters
                .FirstOrDefaultAsync(a => a.AdopterId == adopterDto.AdopterId);

            if (adopter == null)
                throw new KeyNotFoundException("Осиновителят не е намерен.");

            bool emailExists = await _db.Adopters
                .AnyAsync(a => a.Email == email &&
                               a.AdopterId != adopterDto.AdopterId);

            if (emailExists)
                throw new InvalidOperationException("Друг осиновител вече използва този имейл адрес.");

            adopter.Name = adopterDto.Name.Trim();
            adopter.Email = email;
            adopter.Phone = string.IsNullOrWhiteSpace(adopterDto.Phone)
                ? null
                : adopterDto.Phone.Trim();

            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var adopter = await _db.Adopters
                .FirstOrDefaultAsync(a => a.AdopterId == id);

            if (adopter == null)
                throw new KeyNotFoundException("Осиновителят не е намерен.");

            bool hasAdoptedPets = await _db.Pets
                .AnyAsync(p => p.AdopterId == id);

            if (hasAdoptedPets)
                throw new InvalidOperationException(
                    "Осиновителят не може да бъде изтрит, защото има осиновени животни.");

            _db.Adopters.Remove(adopter);
            await _db.SaveChangesAsync();
        }
    }
}
