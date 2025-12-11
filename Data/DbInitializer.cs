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
                new Product { 
                    Name = "Laptop Dell XPS 13", 
                    Price = 15000000, 
                    Image = "https://example.com/laptop.jpg",
                    Description = "Laptop cao cấp với màn hình 13 inch, CPU Intel i7"
                },
                new Product { 
                    Name = "iPhone 14 Pro", 
                    Price = 8000000, 
                    Image = "https://example.com/phone.jpg",
                    Description = "Điện thoại flagship của Apple với camera 48MP"
                },
                new Product { 
                    Name = "Samsung Galaxy Tab S8", 
                    Price = 5000000, 
                    Image = "https://example.com/tablet.jpg",
                    Description = "Tablet Android mạnh mẽ với bút S-Pen"
                },
                new Product { 
                    Name = "Tai nghe Sony WH-1000XM5", 
                    Price = 3000000, 
                    Image = "https://example.com/headphone.jpg",
                    Description = "Tai nghe chống ồn tốt nhất thị trường"
                }
            };

            foreach (var p in products)
            {
                context.Products.Add(p);
            }
            context.SaveChanges();
        }
    }
}