using ProductCrudApp.Data;
using ProductCrudApp.Models;

namespace ProductCrudApp.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { CategoryName = "Electronics" },
                    new Category { CategoryName = "Clothing" },
                    new Category { CategoryName = "Books" }
                );
                context.SaveChanges();
            }

            if (!context.Products.Any())
            {
                var electronicsId = context.Categories.First(c => c.CategoryName == "Electronics").CategoryId;
                var clothingId = context.Categories.First(c => c.CategoryName == "Clothing").CategoryId;
                var booksId = context.Categories.First(c => c.CategoryName == "Books").CategoryId;

                context.Products.AddRange(
                    new Product { ProductName = "Laptop", CategoryId = electronicsId },
                    new Product { ProductName = "Smartphone", CategoryId = electronicsId },
                    new Product { ProductName = "T-Shirt", CategoryId = clothingId },
                    new Product { ProductName = "Jeans", CategoryId = clothingId },
                    new Product { ProductName = "Novel", CategoryId = booksId },
                    new Product { ProductName = "Textbook", CategoryId = booksId }
                );

                context.SaveChanges();
            }
        }
    }
}
