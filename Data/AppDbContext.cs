using Microsoft.EntityFrameworkCore;
using EFCoreDemo.Models;

namespace EFCoreDemo.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Fashion" },
                new Category { Id = 3, Name = "Home Appliances" },
                new Category { Id = 4, Name = "Books" },
                new Category { Id = 5, Name = "Sports & Fitness" },
                new Category { Id = 6, Name = "Beauty & Personal Care" },
                new Category { Id = 7, Name = "Toys & Games" },
                new Category { Id = 8, Name = "Automobile" },
                new Category { Id = 9, Name = "Food & Groceries" },
                new Category { Id = 10, Name = "Health & Wellness" }
            );
        }
    }
}
