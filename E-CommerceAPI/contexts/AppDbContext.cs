using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;


namespace E_CommerceAPI.contexts
{
      public class AppDbContext : DbContext
      {
            public AppDbContext(DbContextOptions options) : base(options)
            {

            }

            public DbSet<Category> Categories { get; set; }
            public DbSet<Color> Colors { get; set; }
            public DbSet<Model> Models { get; set; }
            public DbSet<News> News { get; set; }
            public DbSet<Order> Orders { get; set; }
            public DbSet<OrderDetail> OrderDetails { get; set; }
            public DbSet<Product> Products { get; set; }
            public DbSet<User> Users { get; set; }
            public DbSet<ContactUs> ContactUs { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {

                  modelBuilder.Entity<News>()
                            .HasOne(n => n.User)
                            .WithMany(u => u.News)
                            .HasForeignKey(n => n.UserId)
                            .HasConstraintName("FK_News_User")
                            .OnDelete(DeleteBehavior.Cascade);

                  modelBuilder.Entity<OrderDetail>(entity =>
                  {
                        entity.HasOne(od => od.Order)
                        .WithMany(o => o.OrderDetails)
                        .HasForeignKey(od => od.OrderId)
                        .HasConstraintName("FK_OrderDetails_Order")
                        .OnDelete(DeleteBehavior.Cascade);

                        entity.HasOne(od => od.Product)
                        .WithMany(o => o.OrderDetails)
                        .HasForeignKey(od => od.ProductId)
                        .HasConstraintName("FK_OrderDetails_Product")
                        .OnDelete(DeleteBehavior.Cascade);

                        entity.HasKey(od => new { od.OrderId, od.ProductId });
                  });

                  modelBuilder.Entity<Product>(entity =>
                  {
                        entity.HasOne(p => p.User)
                        .WithMany(u => u.Products)
                        .HasForeignKey(p => p.UserId)
                        .HasConstraintName("FK_Product_User")
                        .OnDelete(DeleteBehavior.Cascade);

                        entity.HasOne(p => p.Color)
                        .WithMany(c => c.Products)
                        .HasForeignKey(p => p.ColorId)
                        .HasConstraintName("FK_Product_Color")
                        .OnDelete(DeleteBehavior.Cascade);

                        entity.HasOne(p => p.Model)
                        .WithMany(m => m.Products)
                        .HasForeignKey(p => p.ModelId)
                        .HasConstraintName("FK_Product_Model")
                        .OnDelete(DeleteBehavior.Cascade);

                        entity.HasOne(p => p.Category)
                        .WithMany(c => c.Products)
                        .HasForeignKey(p => p.CategoryId)
                        .HasConstraintName("FK_Product_Category")
                        .OnDelete(DeleteBehavior.Cascade);
                  });
            }
      }
}