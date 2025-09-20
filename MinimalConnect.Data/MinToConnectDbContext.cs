using Microsoft.EntityFrameworkCore;
using MinToConnect.Core;

namespace MinimalConnect.Data
{
    public class MinToConnectDbContext : DbContext
    {
        public MinToConnectDbContext(DbContextOptions<MinToConnectDbContext> options) : base(options)
        {
            
        }

        public DbSet<House> Houses { get; set; }
    }
}
