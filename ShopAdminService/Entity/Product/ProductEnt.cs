using ShopAdminService.Entity.Categori;
using System.ComponentModel.DataAnnotations;

namespace ShopAdminService.Entity.Product
{
    public class ProductEnt
    {
        [Key]
        public Guid ProductId { get; set; } = Guid.NewGuid();
        public required string ProductName { get; set; }
        public double Price { get; set; }
        public required Uri Images { get; set; }
        public required Category Category { get; set; }
        public Guid CategoryId { get; set; }

        public ICollection<ProductDetail> ProductDetail { get; set; }
        public ICollection<ProductDetail>? Parts { get; set; }
    }
}
