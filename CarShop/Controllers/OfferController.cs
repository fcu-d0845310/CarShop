using CarShop.Dtos.Offer;
using CarShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarShop.Controllers
{
    [Route("api/offers")]
    [ApiController]
    [Authorize]
    public class OfferController : ControllerBase
    {
        private readonly OfferService _offerService;
        public OfferController(OfferService offerService)
        {
            _offerService = offerService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOfferRequest createOfferRequest)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            int offerId = await _offerService.CreateAsync(userId, createOfferRequest);
            return Ok(offerId);
        }

        [HttpGet("/api/me/offers")]   // 開頭是 / 的絕對路由，不接在 api/offers 後面
        public async Task<IActionResult> GetMyOffers()
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            var result = await _offerService.GetMyListAsync(userId);
            return Ok(result);
        }
    }
}
