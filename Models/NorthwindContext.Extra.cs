using Microsoft.EntityFrameworkCore;

namespace Northwind.Ef.Models;

public partial class NorthwindContext
{
    // Реалізація partial-методу, оголошеного в згенерованому контексті: додаткове налаштування моделі.
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().Property(p => p.Barcode).HasMaxLength(20);
    }
}
