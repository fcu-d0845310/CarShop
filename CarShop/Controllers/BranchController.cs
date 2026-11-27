using CarShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarShop.Controllers
{
    [Route("api/branches")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly BranchService _branchService;
        public BranchController(BranchService branchService)
        {
            _branchService = branchService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBranches()
        {
            var branches = await _branchService.GetBranchesAsync();
            return Ok(branches);
        }
    }
}
