using ShopAdminService.Entity.Categori;

namespace ShopAdminService.Models.DtoModel.ProductDto
{
    public class ProductDto
    {
        public required string ProductName { get; set; }
        public double Price { get; set; }
        public required Category Category { get; set; }
        public Guid CategoryId { get; set; }
    }
}
