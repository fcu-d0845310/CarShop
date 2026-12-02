using CarShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarShop.Controllers
{
    [Route("api/me/favorites")]
    [ApiController]
    [Authorize]
    public class FavoriteController : ControllerBase
    {
        private readonly FavoriteService _favoriteService;
        public FavoriteController(FavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetFavorites()
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            var result = await _favoriteService.GetListAsync(userId);
            return Ok(result);
        }

        [HttpPut("{carId}")]
        public async Task<IActionResult> AddFavorite([FromRoute] int carId)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            await _favoriteService.AddAsync(userId, carId);
            return NoContent();
        }

        [HttpDelete("{carId}")]
        public async Task<IActionResult> RemoveFavorite([FromRoute] int carId)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            await _favoriteService.RemoveAsync(userId, carId);
            return NoContent();
        }
    }
}
