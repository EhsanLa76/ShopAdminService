using Microsoft.EntityFrameworkCore;
using ShopAdminService.Entity.Categori;
using ShopAdminService.Entity.OutBox;
using ShopAdminService.Entity.Product;
using ShopAdminService.Entity.Product.Property;

namespace ShopAdminService.Context
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
            
        }

        public DbSet<Category> Category { get; set; }
        public DbSet<Sub> Sub { get; set; }
        public DbSet<ProductProperty> ProductProperty { get; set; }
        public DbSet<PropertyCategory> PropertyCategory { get; set; }
        public DbSet<ProductEnt> ProductEnt { get; set; }
        public DbSet<ProductDetail> ProductDetail { get; set; }
        public DbSet<OutBoxMessage> OutBoxMessage { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasOne(a=>a.Sub1)
                .WithMany(a=>a.SubCat1)
                .HasForeignKey(a=>a.SubId1)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                .HasOne(a => a.Sub2)
                .WithMany(a => a.SubCat2)
                .HasForeignKey(a => a.SubId2)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                .HasOne(a => a.Sub3)
                .WithMany(a => a.SubCat3)
                .HasForeignKey(a => a.SubId3)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ProductEnt>()
                .HasOne(a=>a.Category)
                .WithMany(a=>a.Products)
                .HasForeignKey(a=>a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ProductDetail>()
                .HasOne(a=>a.Product)
                .WithMany(b=>b.ProductDetail)
                .HasForeignKey(b=>b.ProductId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ProductDetail>()
                .HasOne(a=>a.Property)
                .WithMany(b=>b.Details)
                .HasForeignKey(c=>c.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ProductDetail>()
                .HasOne(a=>a.Part)
                .WithMany(b=>b.Parts)
                .HasForeignKey(c=>c.PartId)
                .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<PropertyCategory>()
                .HasOne(a => a.ProductProperty)
                .WithMany(b => b.PropertyCategory)
                .HasForeignKey(a => a.ProductPropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PropertyCategory>()
                .HasOne(a => a.Category)
                .WithMany(b => b.PropertyCategory)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            





        }

    }
}
