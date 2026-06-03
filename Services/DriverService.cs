using Microsoft.EntityFrameworkCore;
using Traffic_lights.Data;
using Traffic_lights.Dto;
using Traffic_lights.Models;

namespace Traffic_lights.Services
{
    public class DriverService
    {
        private readonly AppDbContext _db;

        public DriverService(AppDbContext db)
        {
            _db = db;
        }

        // 1. Get All Drivers
        public async Task<IEnumerable<Driver>> GetAllDriversAsync()
        {
            return await _db.Drivers.ToListAsync();
        }

        // 2. Get Driver by ID
        public async Task<Driver?> GetDriverByIdAsync(int id)
        {
            return await _db.Drivers
                .Include(d => d.Routes)
                .FirstOrDefaultAsync(d => d.DriverId == id);
        }

        // 3. Create Driver (with unique constraint pre-checks)
        public async Task<(Driver? Driver, string? ErrorMessage)> CreateDriverAsync(CreateDriverDto dto)
        {
            var licenseExists = await _db.Drivers.AnyAsync(d => d.LicenseNumber == dto.LicenseNumber);
            if (licenseExists) return (null, $"License number '{dto.LicenseNumber}' is already registered.");

            var plateExists = await _db.Drivers.AnyAsync(d => d.VehiclePlate == dto.VehiclePlate);
            if (plateExists) return (null, $"Vehicle plate '{dto.VehiclePlate}' is already registered.");

            var driver = new Driver
            {
                FullName = dto.FullName,
                LicenseNumber = dto.LicenseNumber,
                VehiclePlate = dto.VehiclePlate,
                Phone = dto.Phone,
                CreatedAt = DateTime.UtcNow
            };

            _db.Drivers.Add(driver);
            await _db.SaveChangesAsync();

            return (driver, null);
        }

        // 4. Update Driver
        public async Task<(bool Success, string? ErrorMessage)> UpdateDriverAsync(int id, UpdateDriverDto dto)
        {
            var driver = await _db.Drivers.FindAsync(id);
            if (driver == null) return (false, "Driver not found.");

            // Check if changing the license number conflicts with someone else
            if (driver.LicenseNumber != dto.LicenseNumber)
            {
                var licenseConflict = await _db.Drivers.AnyAsync(d => d.LicenseNumber == dto.LicenseNumber && d.DriverId != id);
                if (licenseConflict) return (false, $"License number '{dto.LicenseNumber}' is owned by another driver.");
            }

            // Check if changing the plate conflicts with someone else
            if (driver.VehiclePlate != dto.VehiclePlate)
            {
                var plateConflict = await _db.Drivers.AnyAsync(d => d.VehiclePlate == dto.VehiclePlate && d.DriverId != id);
                if (plateConflict) return (false, $"Vehicle plate '{dto.VehiclePlate}' is assigned to another vehicle.");
            }

            driver.FullName = dto.FullName;
            driver.LicenseNumber = dto.LicenseNumber;
            driver.VehiclePlate = dto.VehiclePlate;
            driver.Phone = dto.Phone;

            try
            {
                await _db.SaveChangesAsync();
                return (true, null);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_db.Drivers.Any(e => e.DriverId == id)) return (false, "Driver not found.");
                throw;
            }
        }

        // 5. Delete Driver
        public async Task<bool> DeleteDriverAsync(int id)
        {
            var driver = await _db.Drivers
                .Include(d => d.Routes)
                .FirstOrDefaultAsync(d => d.DriverId == id);

            if (driver == null) return false;

            // Cascade delete clean-up: Remove historical routes tied to this driver first if tracking is strict
            if (driver.Routes.Any())
            {
                _db.Routes.RemoveRange(driver.Routes);
            }

            _db.Drivers.Remove(driver);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}