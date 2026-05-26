using ShopAdminService.Entity.Product;
using ShopAdminService.Entity.Product.Property;
using System.ComponentModel.DataAnnotations;

namespace ShopAdminService.Entity.Categori
{
    public class Category
    {
        [Key]
        public Guid CategoryId { get; set; } = Guid.NewGuid();
        public required string Text { get; set; }
        public required Sub Sub1 { get; set; }
        public Guid SubId1 { get; set; }

        public Sub? Sub2 { get; set; }
        public Guid? SubId2 { get; set; }

        public Sub? Sub3 { get; set; }
        public Guid? SubId3 { get; set; }

        public ICollection<PropertyCategory> PropertyCategory { get; set; }
        public required ICollection<ProductEnt> Products { get; set; }
    }
}
