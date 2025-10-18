using Microsoft.EntityFrameworkCore;

namespace VNEShop.Models
{
    public class ProductsContext : DbContext
    {
        public ProductsContext(DbContextOptions<ProductsContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Sizes).HasColumnType("text[]");
            });


            // Начальные данные
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Title = "Футболка", Description = "Хлопковая футболка", Price = 990, Category = "Одежда", Sizes = new List<string> { "S", "M", "L" } },
                new Product { Id = 2, Title = "Кроссовки", Description = "Спортивные кроссовки", Price = 5990, Category = "Обувь", Sizes = new List<string> { "39", "40", "41", "42" } }
            );
        }
    }
}
