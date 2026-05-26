using ShopAdminService.Entity.Categori;

namespace ShopAdminService.Models.DtoModel.ProductDto
{
    public class GetProductDto
    {
        public Guid ProductId { get; set; }
        public required string ProductName { get; set; }
        public double Price { get; set; }
        public required Uri Images { get; set; }
    }
}
