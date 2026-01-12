using Microsoft.EntityFrameworkCore;
using Simulyasiya1MPA101.Models;

namespace Simulyasiya1MPA101.Contexts
{
    public class AppDbContext:IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions options):base(options)
        {
            
        }

    }
}
