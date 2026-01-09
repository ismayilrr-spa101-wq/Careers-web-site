using Careers_wab_site.Models;
using Microsoft.EntityFrameworkCore;

namespace Careers_wab_site.Data
{
    public class CareersDbContext : DbContext
    {
        public CareersDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Card> cards { get; set; }
    }
}
