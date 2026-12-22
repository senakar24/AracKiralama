using AracKiralama.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories
{
    public class CarRepository : GenericRepository<Car>
    {
        public CarRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Car>> GetAllWithDetailsAsync()
        {
            var cars = await _context.Cars.ToListAsync();
            await _context.Brands.LoadAsync();
            await _context.Categories.LoadAsync();
            await _context.Reviews.LoadAsync();
            return cars.OrderBy(c => c.Brand!.Name).ThenBy(c => c.Model).ToList();
        }

        public async Task<Car?> GetWithDetailsAsync(int id)
        {
            return await _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.Reviews!).ThenInclude(v => v.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
