using CarWorld.Application.Interfaces;
using CarWorld.Data;
using CarWorld.Data.Entities;
using CarWorld.DTO;
using Microsoft.EntityFrameworkCore;

namespace CarWorld.Implementation.Services
{
    public class CarService : ICarService
    {
        private readonly AppDbContext _context;
        public CarService(AppDbContext context) => _context = context;

        public async Task<List<CarDto>> GetCarsAsync(int page, int pageSize, string? status)
        {
            var query = _context.Cars.AsQueryable();

            if (!string.IsNullOrEmpty(status) && status != "All")
                query = query.Where(c => c.Status == status);

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CarDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Price = c.Price,
                    DueDate = c.DueDate,
                    Status = c.Status
                })
                .ToListAsync();
        }

        public async Task<CarDto?> GetCarByIdAsync(int id)
        {
            var c = await _context.Cars.FindAsync(id);
            return c == null ? null : new CarDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                Price = c.Price,
                DueDate = c.DueDate,
                Status = c.Status
            };
        }

        public async Task<CarDto> CreateCarAsync(CarDto dto)
        {
            var entity = new CarItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                DueDate = dto.DueDate,
                Status = dto.Status
            };

            _context.Cars.Add(entity);
            await _context.SaveChangesAsync();

            dto.Id = entity.Id;
            return dto;
        }

        public async Task<CarDto?> UpdateCarAsync(int id, CarDto dto)
        {
            var entity = await _context.Cars.FindAsync(id);
            if (entity == null) return null;

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.Price = dto.Price;
            entity.DueDate = dto.DueDate;
            entity.Status = dto.Status;
            entity.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteCarAsync(int id)
        {
            var entity = await _context.Cars.FindAsync(id);
            if (entity == null) return false;

            _context.Cars.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
