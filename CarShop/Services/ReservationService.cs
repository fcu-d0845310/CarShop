using CarShop.Data;
using CarShop.Data.Constants;
using CarShop.Data.Entities;
using CarShop.Dtos.Reservation;
using CarShop.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Services
{
    public class ReservationService
    {
        private const int MinHoursAhead = 1;    // 預約時間至少 1 小時後
        private const int MaxDaysAhead = 60;    // 最遠 60 天內

        private readonly AppDbContext _appDbContext;

        public ReservationService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<int> CreateAsync(int userId, CreateReservationRequest createReservationRequest)
        {
       
            DateTime reservationDate = createReservationRequest.ReservationDate!.Value.UtcDateTime;//改utc時間
            DateTime now = DateTime.UtcNow;

            if (reservationDate < now.AddHours(MinHoursAhead) || reservationDate > now.AddDays(MaxDaysAhead))
            {
                throw new BadRequestException($"預約時間須在 {MinHoursAhead} 小時後、{MaxDaysAhead} 天內");
            }

            string? carStatus = await _appDbContext.Cars
                .Where(c => c.Id == createReservationRequest.CarId)
                .Select(c => c.Status)
                .FirstOrDefaultAsync();

            if (carStatus == null || carStatus == CarStatus.Sold)
            {
                throw new NotFoundException("該車輛已不存在");
            }

            if (carStatus != CarStatus.Available)
            {
                throw new ConflictException("此車輛目前無法預約");
            }

            bool hasPending = await _appDbContext.Reservations
                .AnyAsync(r => r.UserId == userId
                    && r.CarId == createReservationRequest.CarId
                    && r.Status == ReservationStatus.Pending);

            if (hasPending)
            {
                throw new ConflictException("您對這台車已有審核中的預約");
            }

            var reservation = new Reservation
            {
                CarId = createReservationRequest.CarId,
                UserId = userId,
                ReservationDate = reservationDate,
                Status = ReservationStatus.Pending,
                CreatedAt = now
            };

            _appDbContext.Reservations.Add(reservation);
            await _appDbContext.SaveChangesAsync();

            return reservation.Id;
        }

        public async Task<List<ReservationItem>> GetMyListAsync(int userId)
        {
            return await _appDbContext.Reservations
                .AsNoTracking()
                .Where(r => r.UserId == userId)   // 已售出的車照樣列出，由 CarStatus 告知前端
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .Select(r => new ReservationItem
                {
                    Id = r.Id,
                    ReservationDate = DateTime.SpecifyKind(r.ReservationDate, DateTimeKind.Utc),
                    Status = r.Status,
                    CreatedAt = DateTime.SpecifyKind(r.CreatedAt, DateTimeKind.Utc),
                    CarId = r.CarId,
                    Brand = r.Car.Brand,
                    Model = r.Car.Model,
                    ProductionYear = r.Car.ProductionYear,
                    CarStatus = r.Car.Status,
                    PrimaryImageUrl = r.Car.CarImages
                        .OrderByDescending(i => i.IsPrimary)
                        .ThenBy(i => i.Id)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault(),
                    BranchName = r.Car.Branch.Name,
                    BranchAddress = r.Car.Branch.Address
                })
                .ToListAsync();
        }
    }
}
