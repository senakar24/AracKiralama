using AracKiralama.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>
    {
        public EmployeeRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Employee>> GetAllWithLocationAsync()
        {
            return await _context.Employees
                .Include(e => e.Location)
                .OrderBy(e => e.LocationId).ThenBy(e => e.FullName)
                .ToListAsync();
        }
    }
}
