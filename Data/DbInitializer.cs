using ProductManagement.Models;

namespace ProductManagement.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Products.Any())
            {
                return;
            }

            var products = new Product[]
            {
                new Product { Name = "Laptop", Price = 15000000, Image = "https://example.com/laptop.jpg" },
                new Product { Name = "Điện thoại", Price = 8000000, Image = "https://example.com/phone.jpg" },
                new Product { Name = "Tablet", Price = 5000000, Image = "https://example.com/tablet.jpg" }
            };

            foreach (var p in products)
            {
                context.Products.Add(p);
            }
            context.SaveChanges();
        }
    }
}