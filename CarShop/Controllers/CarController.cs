using CarShop.Dtos.Car;
using CarShop.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarShop.Controllers
{
    [Route("api/cars")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private readonly CarService _carService;
        public CarController(CarService carService)
        {
            _carService = carService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCarsAsync([FromQuery] CarQuery carQuery)
        {
           var result = await _carService.GetCarsAsync(carQuery);
           return Ok(result);
        }

        [HttpGet("{carId}")]
        public async Task<IActionResult> GetCarById([FromRoute]int carId)
        {
            var car = await _carService.GetCarAsync(carId);
            return Ok(car);
        }

        // 這裡前面加上/ 是完整路徑不會接在 api/cars 後面
        [HttpGet("/api/brands")]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _carService.GetBrandsAsync();
            return Ok(brands);
        }
    }
}
