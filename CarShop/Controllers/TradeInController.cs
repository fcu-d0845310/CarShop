using CarShop.Dtos.TradeIn;
using CarShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarShop.Controllers
{
    [Route("api/trade-ins")]
    [ApiController]
    [Authorize]
    public class TradeInController : ControllerBase
    {
        private readonly TradeInService _tradeInService;
        public TradeInController(TradeInService tradeInService)
        {
            _tradeInService = tradeInService;
        }

        [HttpPost]
        [RequestSizeLimit(55 * 1024 * 1024)]   // 最多 10 張 × 5MB，加上其他欄位；預設上限約 28.6MB 不夠
        public async Task<IActionResult> Create([FromForm] CreateTradeInRequest createTradeInRequest, CancellationToken ct)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            int tradeInId = await _tradeInService.CreateAsync(userId, createTradeInRequest, ct);
            return Ok(tradeInId);
        }

        [HttpGet("/api/me/trade-ins")]   // 開頭是 / 的絕對路由，不接在 api/trade-ins 後面
        public async Task<IActionResult> GetMyTradeIns()
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            var result = await _tradeInService.GetMyListAsync(userId);
            return Ok(result);
        }
    }
}
