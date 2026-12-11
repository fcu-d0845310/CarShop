using CarShop.Dtos.Me;
using CarShop.Infrastructure.Security;
using CarShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace CarShop.Controllers
{
    [Route("api/me")]
    [ApiController]
    
    public class MeController : ControllerBase
    {
        private readonly MeService _meService;
        public MeController(MeService meService)
        {
            _meService = meService;
        }

        [HttpGet]
        [Authorize(Policy = AuthPolicy.AllowIncompleteProfile)]
        public async Task<IActionResult> GetProfile()
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            return Ok(await _meService.GetAsync(userId));
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateMeRequest updateMeRequest)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            return Ok(await _meService.UpdateAsync(userId, updateMeRequest));
        }
    }
}
