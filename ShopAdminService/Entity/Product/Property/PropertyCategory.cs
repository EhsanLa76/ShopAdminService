using ShopAdminService.Entity.Categori;
using System.ComponentModel.DataAnnotations;

namespace ShopAdminService.Entity.Product.Property
{
    public class PropertyCategory
    {
        [Key]
        public Guid PCId { get; set; }
        public required ProductProperty ProductProperty { get; set; }
        public Guid ProductPropertyId { get; set; }

        public required Category Category { get; set; }
        public Guid CategoryId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
