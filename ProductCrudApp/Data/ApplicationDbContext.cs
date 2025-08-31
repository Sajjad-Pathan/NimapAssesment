using Microsoft.EntityFrameworkCore;
using ProductCrudApp.Models;


namespace ProductCrudApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.CategoryId);
                entity.Property(e => e.CategoryId).UseIdentityAlwaysColumn();
                entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();

                
                entity.HasData(
                    new Category { CategoryId = 1, CategoryName = "Electronics" },
                    new Category { CategoryId = 2, CategoryName = "Clothing" },
                    new Category { CategoryId = 3, CategoryName = "Books" }
                );
            });

            
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId);
                entity.Property(e => e.ProductId).UseIdentityAlwaysColumn();
                entity.Property(e => e.ProductName).HasMaxLength(100).IsRequired();

                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Cascade);

           
            });
        }
    }
}