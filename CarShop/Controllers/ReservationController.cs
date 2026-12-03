using CarShop.Dtos.Reservation;
using CarShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarShop.Controllers
{
    [Route("api/reservations")]
    [ApiController]
    [Authorize]
    public class ReservationController : ControllerBase
    {
        private readonly ReservationService _reservationService;
        public ReservationController(ReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReservationRequest createReservationRequest)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            int reservationId = await _reservationService.CreateAsync(userId, createReservationRequest);
            return Ok(reservationId);
        }

        [HttpGet("/api/me/reservations")]   // 開頭是 / 的絕對路由，不接在 api/reservations 後面
        public async Task<IActionResult> GetMyReservations()
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            var result = await _reservationService.GetMyListAsync(userId);
            return Ok(result);
        }
    }
}
