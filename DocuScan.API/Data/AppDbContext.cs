using DocuScan.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocuScan.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Document> Documents { get; set; }
    }
}
