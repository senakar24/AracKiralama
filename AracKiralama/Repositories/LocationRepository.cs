using AracKiralama.Models;

namespace AracKiralama.Repositories
{
    public class LocationRepository : GenericRepository<Location>
    {
        public LocationRepository(AppDbContext context) : base(context)
        {
        }
    }
}
