using ShopAdminService.Entity.Product;
using ShopAdminService.Entity.Product.Property;

namespace ShopAdminService.Models.DtoModel.ProductDto
{
    public class Get_verProductDetailDto
    {
        public required string PropertyName { get; set; }
        public string? PartName { get; set; }
        public Guid? PartId { get; set; }
        public string? Text { get; set; }
    }
}
