using HM_webapi_7.Model;
using Microsoft.EntityFrameworkCore; 

namespace HM_webapi_7
{
    public class ProductsDbContext : DbContext
    {
        public  DbSet<ProductEntity> Products { get; set; }
        public DbSet<ProductImageEntity> ProductImages { get; set; }
        public DbSet<UserEntity> Users { get; set; }


        public ProductsDbContext(DbContextOptions<ProductsDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserEntity>().HasData(
                new UserEntity("admin", "qy7SXTWZm86/tn8uQ3lYRg==:DuPsZp9D43HB4kkfYUIJZXGcGEOt19pc1ktc7mE3MsA=")
                {
                    Id = Guid.Parse("5b8f3c1e-7a42-4d6b-9e10-2c4a8f6d1b37"),
                    Role = "Admin"
                });
        }

    }
}
