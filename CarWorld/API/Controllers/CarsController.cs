using CarWorld.Application.Interfaces;
using CarWorld.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarWorld.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly ICarService _service;
        public CarsController(ICarService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetCars(int page = 1, int pageSize = 5, string? status = null)
        {
            var result = await _service.GetCarsAsync(page, pageSize, status);
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetCar(int id)
        {
            var car = await _service.GetCarByIdAsync(id);
            return car == null ? NotFound() : Ok(car);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CarDto dto)
        {
            var car = await _service.CreateCarAsync(dto);
            return Ok(car);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CarDto dto)
        {
            var updated = await _service.UpdateCarAsync(id, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteCarAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
