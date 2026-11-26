using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Northwind.Ef.Models;

/// <summary>Фабрика контексту для інструментів часу проєктування (dotnet ef migrations / database update).</summary>
public class NorthwindContextFactory : IDesignTimeDbContextFactory<NorthwindContext>
{
    public NorthwindContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<NorthwindContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=NorthwindEf;Integrated Security=true;TrustServerCertificate=true")
            .Options;
        return new NorthwindContext(options);
    }
}
