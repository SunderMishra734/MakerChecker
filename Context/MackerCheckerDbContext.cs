using MakerChecker.Models.DBEntities;
using Microsoft.EntityFrameworkCore;

namespace MakerChecker.Context
{
    public class MackerCheckerDbContext : DbContext
    {
        public MackerCheckerDbContext(DbContextOptions<MackerCheckerDbContext> options)
            : base(options)
        {
        }

        public DbSet<FileMetaData> FileMetaData { get; set; }
        public DbSet<FileData> FileData { get; set; }
    }
}
