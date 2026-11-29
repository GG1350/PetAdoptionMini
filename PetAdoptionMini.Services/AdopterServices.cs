using PetAdoptionMini.Data;
using PetAdoptionMini.Data.Entities;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PetAdoptionMini.Services.Interfaces;

namespace PetAdoptionMini.Services
{
    public class AdopterServices:IAdopterServices
    {
        private readonly PetAdoptionMiniDbContext _db;
        public AdopterServices(PetAdoptionMiniDbContext db)
        {
            _db = db;
        }

        public async Task<List<Adopter>> GetAllAsync()
        {
            return await _db.Adopters
                .AsNoTracking()
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        public async Task<Adopter?> GetByIdAsync(Guid id)
        {
            return await _db.Adopters
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AdopterId == id);
        }

        public async Task CreateAsync(Adopter adopter)
        {
            ValidateAdopter(adopter);

            adopter.Name = adopter.Name.Trim();
            adopter.Email = adopter.Email.Trim();
            bool emailExists = await _db.Adopters.AnyAsync(a => a.Email == adopter.Email);

            if (emailExists)
            {
                throw new InvalidOperationException("Кандидат с този имейл вече съществува.");
            }

            adopter.Phone = string.IsNullOrWhiteSpace(adopter.Phone)
                ? null
                : adopter.Phone.Trim();

            adopter.AdopterId = Guid.NewGuid();

            _db.Adopters.Add(adopter);

            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Adopter adopter)
        {
            ValidateAdopter(adopter);

            var existingAdopter = await _db.Adopters
                .FirstOrDefaultAsync(
                    a => a.AdopterId == adopter.AdopterId);

            if (existingAdopter == null)
            {
                throw new InvalidOperationException("Кандидатът за осиновяване не е намерен.");
            }
            string newEmail = adopter.Email.Trim();

            bool emailExists = await _db.Adopters
                .AnyAsync(a =>
                    a.Email == newEmail &&
                    a.AdopterId != adopter.AdopterId);

            if (emailExists)
            {
                throw new InvalidOperationException("Кандидат с този имейл вече съществува.");
            }

            existingAdopter.Name = adopter.Name.Trim();
            existingAdopter.Email = newEmail;
            existingAdopter.Phone =
                string.IsNullOrWhiteSpace(adopter.Phone)
                    ? null
                    : adopter.Phone.Trim();

            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var adopter = await _db.Adopters
                .FirstOrDefaultAsync(a => a.AdopterId == id);

            if (adopter == null)
            {
                throw new InvalidOperationException("Кандидатът за осиновяване не е намерен.");
            }

            bool hasAdoptedPets = await _db.Pets
                .AnyAsync(p => p.AdopterId == id);

            if (hasAdoptedPets)
            {
                throw new InvalidOperationException(
                    "Кандидатът не може да бъде изтрит, защото е осиновил животни.");
            }

            _db.Adopters.Remove(adopter);

            await _db.SaveChangesAsync();
        }

        private static void ValidateAdopter(Adopter adopter)
        {
            if (adopter == null)
            {
                throw new ArgumentNullException(nameof(adopter));
            }

            if (string.IsNullOrWhiteSpace(adopter.Name))
            {
                throw new ArgumentException(
                    "Името на кандидата е задължително.");
            }

            if (string.IsNullOrWhiteSpace(adopter.Email))
            {
                throw new ArgumentException(
                    "Имейлът е задължителен.");
            }

            if (!new EmailAddressAttribute().IsValid(adopter.Email.Trim()))
            {
                throw new ArgumentException(
                    "Въведеният имейл адрес е невалиден.");
            }
        }
    }
}
