using AracKiralama.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories
{
    public class RentalRepository : GenericRepository<Rental>
    {
        public RentalRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Rental>> GetAllWithDetailsAsync()
        {
            var rentals = await _context.Rentals.ToListAsync();
            await _context.Brands.LoadAsync();
            await _context.Cars.LoadAsync();
            await _context.Locations.LoadAsync();
            await _context.Users.LoadAsync();
            await _context.Reviews.LoadAsync();
            return rentals.OrderByDescending(r => r.StartDate).ToList();
        }

        public async Task<Rental?> GetByCodeAsync(string code)
        {
            return await _context.Rentals
                .Include(r => r.Car).ThenInclude(c => c!.Brand)
                .Include(r => r.User)
                .Include(r => r.PickupLocation)
                .Include(r => r.ReturnLocation)
                .Include(r => r.Logs)
                .FirstOrDefaultAsync(r => r.ReservationCode == code);
        }

        public async Task<Rental?> GetDetailAsync(int id)
        {
            return await _context.Rentals
                .Include(r => r.Car).ThenInclude(c => c!.Brand)
                .Include(r => r.Car).ThenInclude(c => c!.Category)
                .Include(r => r.User)
                .Include(r => r.PickupLocation)
                .Include(r => r.ReturnLocation)
                .Include(r => r.Logs)
                .Include(r => r.Review)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public string NewReservationCode()
        {
            const string harfler = "ABCDEFGHJKLMNPRSTUVYZ23456789";
            string code;
            do
            {
                code = "DG" + new string(Enumerable.Range(0, 6).Select(_ => harfler[Random.Shared.Next(harfler.Length)]).ToArray());
            }
            while (_context.Rentals.Any(r => r.ReservationCode == code));
            return code;
        }

        public bool IsCarAvailable(int carId, DateTime start, DateTime end, int excludeRentalId = 0)
        {
            var tomorrow = DateTime.Today.AddDays(1);
            var conflict = _context.Rentals.Any(r =>
                r.CarId == carId &&
                r.Id != excludeRentalId &&
                r.Status != RentalStatus.Iptal &&
                r.Status != RentalStatus.Tamamlandi &&
                r.StartDate < end &&
                (r.EndDate > start ||
                 (r.Status == RentalStatus.Kirada && r.EndDate < tomorrow && start < tomorrow)));

            return !conflict;
        }

        public Rental? GetActiveRentalOfCar(int carId, int excludeRentalId = 0)
        {
            return _context.Rentals.FirstOrDefault(r => r.CarId == carId && r.Id != excludeRentalId && r.Status == RentalStatus.Kirada);
        }

        public static int CalculateDays(DateTime start, DateTime end)
        {
            var days = (end.Date - start.Date).Days;
            return days < 1 ? 1 : days;
        }
    }
}
