using CarShop.Data;
using CarShop.Dtos.Branch;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Services
{
    public class BranchService
    {
        private readonly AppDbContext _appDbContext;

        public BranchService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<List<BranchItem>> GetBranchesAsync()
        {
            // 分店很少，不分頁
            var branches = await _appDbContext.Branches.AsNoTracking()
                .OrderBy(b => b.Id)
                .Select(b => new BranchItem
                {
                    Id = b.Id,
                    Name = b.Name,
                    Address = b.Address,
                    Phone = b.Phone
                })
                .ToListAsync();

            return branches;
        }
    }
}
