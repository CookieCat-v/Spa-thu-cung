using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.IO;

namespace QuanLy.Data
{
    public class AppDbContextFactory
        : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            Directory.CreateDirectory(
                Path.GetDirectoryName(DatabaseConfig.DbPath)!);

            var optionsBuilder =
                new DbContextOptionsBuilder<AppDbContext>();

            optionsBuilder.UseSqlite(
                DatabaseConfig.ConnectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}