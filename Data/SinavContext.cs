using Microsoft.EntityFrameworkCore;
using sınav.Models;

namespace sınav.Data
{
    public class SinavContext : DbContext
    {
        public SinavContext(DbContextOptions<SinavContext> options) : base(options)
        {
        }
        public DbSet<Kullanici> Kullanicilar { get; set; }
    }
}
