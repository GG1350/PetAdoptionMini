using PetAdoptionMini.Data;
using PetAdoptionMini.Data.Entities;
using PetAdoptionMini.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace PetAdoptionMini.Services
{
    public class ShelterServices:IShelterServices
    {
        private readonly PetAdoptionMiniDbContext _db;

        public ShelterServices(PetAdoptionMiniDbContext db)
        {
            _db = db;
        }

        public async Task<List<Shelter>> GetAllAsync()
        {
            return await _db.Shelters
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Shelter?> GetByIdAsync(Guid id)
        {
            return await _db.Shelters
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.ShelterId == id);
        }

        public async Task CreateAsync(Shelter shelter)
        {
            if (string.IsNullOrWhiteSpace(shelter.Name))
            {
                throw new ArgumentException(
                    "Името на приюта е задължително.");
            }

            if (string.IsNullOrWhiteSpace(shelter.Settlement))
            {
                throw new ArgumentException(
                    "Населеното място е задължително.");
            }

            shelter.Name = shelter.Name.Trim();
            shelter.Settlement = shelter.Settlement.Trim();

            shelter.Address = string.IsNullOrWhiteSpace(shelter.Address)
                ? null
                : shelter.Address.Trim();

            shelter.Phone = string.IsNullOrWhiteSpace(shelter.Phone)
                ? null
                : shelter.Phone.Trim();

            shelter.ShelterId = Guid.NewGuid();

            _db.Shelters.Add(shelter);

            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Shelter shelter)
        {
            if (string.IsNullOrWhiteSpace(shelter.Name))
            {
                throw new ArgumentException(
                    "Името на приюта е задължително.");
            }

            if (string.IsNullOrWhiteSpace(shelter.Settlement))
            {
                throw new ArgumentException(
                    "Населеното място е задължително.");
            }

            var existingShelter = await _db.Shelters
                .FirstOrDefaultAsync(
                    s => s.ShelterId == shelter.ShelterId);

            if (existingShelter == null)
            {
                throw new InvalidOperationException(
                    "Приютът не е намерен.");
            }

            existingShelter.Name = shelter.Name.Trim();
            existingShelter.Settlement = shelter.Settlement.Trim();

            existingShelter.Address =
                string.IsNullOrWhiteSpace(shelter.Address)
                    ? null
                    : shelter.Address.Trim();

            existingShelter.Phone =
                string.IsNullOrWhiteSpace(shelter.Phone)
                    ? null
                    : shelter.Phone.Trim();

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
