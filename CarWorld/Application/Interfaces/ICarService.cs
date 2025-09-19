using CarWorld.DTO;

namespace CarWorld.Application.Interfaces
{
    public interface ICarService
    {
        Task<List<CarDto>> GetCarsAsync(int page, int pageSize, string? status);
        Task<CarDto?> GetCarByIdAsync(int id);
        Task<CarDto> CreateCarAsync(CarDto dto);
        Task<CarDto?> UpdateCarAsync(int id, CarDto dto);
        Task<bool> DeleteCarAsync(int id);
    }
}
