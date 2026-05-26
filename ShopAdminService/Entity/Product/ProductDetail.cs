using ShopAdminService.Entity.Product.Property;

namespace ShopAdminService.Entity.Product
{
    public class ProductDetail
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public required ProductEnt Product { get; set; }
        public Guid ProductId { get; set; }

        public required ProductProperty Property { get; set; }
        public Guid PropertyId { get; set; }

        public ProductEnt? Part{ get; set; }
        public Guid? PartId { get; set; }
        public string? Text { get; set; }

        public bool isDelete { get; set; } = false;
    }
}
