using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using LabOTP_24.Data;

namespace LabOTP_24.Data
{
    public class DataContextFactory : IDesignTimeDbContextFactory<DataContext>
    {
        public DataContext CreateDbContext(string[] args)
        {
            string connectionString = "Host=localhost;Port=5432;Database=hotel_db;Username=postgres;Password=12345";

            var optionsBuilder = new DbContextOptionsBuilder<DataContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new DataContext(connectionString);
        }
    }
}