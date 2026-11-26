using Microsoft.EntityFrameworkCore;
using Northwind.Ef.Models;

// ПР 3.3. EF Core, Database First (Scaffold). Запити 3–6 з ПР 1.2 (варіант 5) мовою LINQ.
const string connection =
    "Server=(localdb)\\MSSQLLocalDB;Database=NorthwindEf;Integrated Security=true;TrustServerCertificate=true";

var options = new DbContextOptionsBuilder<NorthwindContext>().UseSqlServer(connection).Options;
using var db = new NorthwindContext(options);

void H(string t) { Console.WriteLine(); Console.WriteLine($"=== {t} ==="); }

H("Підключення");
Console.WriteLine($"Провайдер: {db.Database.ProviderName}; клієнтів: {db.Customers.Count()}, замовлень: {db.Orders.Count()}, продуктів: {db.Products.Count()}");

// Запит 3. Мінімальна та максимальна ціна продуктів у кожного постачальника.
H("Запит 3. Мін./макс. ціна продуктів у кожного постачальника");
var q3 = db.Products
    .Where(p => p.Supplier != null)
    .GroupBy(p => new { p.SupplierId, p.Supplier!.CompanyName })
    .Select(g => new { g.Key.SupplierId, g.Key.CompanyName, MinPrice = g.Min(p => p.UnitPrice), MaxPrice = g.Max(p => p.UnitPrice) })
    .OrderBy(x => x.SupplierId);
Console.WriteLine("SQL, згенерований EF Core:\n" + q3.ToQueryString());
var r3 = q3.ToList();
foreach (var x in r3.Take(8)) Console.WriteLine($"{x.SupplierId,-3} {x.CompanyName,-38} {x.MinPrice,8:N2} {x.MaxPrice,8:N2}");
Console.WriteLine($"... усього рядків: {r3.Count}");

// Запит 4. Ідентифікатори замовлень та імена працівників для замовлень, надісланих після потрібної дати (37 рядків).
H("Запит 4. Замовлення, надіслані після потрібної дати (Join через навігаційну властивість)");
var q4 = db.Orders
    .Where(o => o.ShippedDate > o.RequiredDate)
    .Select(o => new { o.OrderId, o.Employee!.FirstName, o.Employee.LastName, o.RequiredDate, o.ShippedDate })
    .OrderBy(x => x.OrderId);
Console.WriteLine("SQL, згенерований EF Core:\n" + q4.ToQueryString());
var r4 = q4.ToList();
foreach (var x in r4.Take(6)) Console.WriteLine($"{x.OrderId,-6} {x.FirstName,-10} {x.LastName,-12} {x.RequiredDate:yyyy-MM-dd} {x.ShippedDate:yyyy-MM-dd}");
Console.WriteLine($"... усього рядків: {r4.Count}");

// Запит 5. Загальна кількість замовлених продуктів; лише ті, для яких замовлена кількість менше 200 (5 рядків).
H("Запит 5. Загальна кількість замовлених одиниць (< 200): групування + HAVING");
var q5 = db.OrderDetails
    .GroupBy(od => new { od.ProductId, od.Product.ProductName })
    .Select(g => new { g.Key.ProductId, g.Key.ProductName, TotalQuantity = g.Sum(od => (int)od.Quantity) })
    .Where(x => x.TotalQuantity < 200)
    .OrderBy(x => x.TotalQuantity);
Console.WriteLine("SQL, згенерований EF Core:\n" + q5.ToQueryString());
var r5 = q5.ToList();
foreach (var x in r5) Console.WriteLine($"{x.ProductId,-3} {x.ProductName,-28} {x.TotalQuantity}");
Console.WriteLine($"усього рядків: {r5.Count}");

// Запит 6. Назви продуктів-приправ («Condiments») — підзапит (12 рядків).
H("Запит 6. Продукти категорії «Condiments» (підзапит)");
var q6 = db.Products
    .Where(p => db.Categories.Where(c => c.CategoryName == "Condiments").Select(c => c.CategoryId).Contains(p.CategoryId!.Value))
    .OrderBy(p => p.ProductName)
    .Select(p => p.ProductName);
Console.WriteLine("SQL, згенерований EF Core:\n" + q6.ToQueryString());
var r6 = q6.ToList();
foreach (var n in r6) Console.WriteLine(n);
Console.WriteLine($"усього рядків: {r6.Count}");

// Використання нової колонки Barcode (після міграції AddProductBarcode): запис і читання через EF Core.
H("Нова колонка Products.Barcode (після другої міграції)");
var product = db.Products.First(p => p.ProductId == 1);
Console.WriteLine($"До зміни:  {product.ProductName}, Barcode = {product.Barcode ?? "NULL"}");
product.Barcode = "4820024700016";
db.SaveChanges();
Console.WriteLine($"Після SaveChanges: Barcode = {db.Products.AsNoTracking().First(p => p.ProductId == 1).Barcode}");
product.Barcode = null;      // повертаємо вихідне значення
db.SaveChanges();
