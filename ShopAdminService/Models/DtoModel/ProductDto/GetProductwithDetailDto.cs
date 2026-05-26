using ShopAdminService.Entity.Categori;

namespace ShopAdminService.Models.DtoModel.ProductDto
{
    public class GetProductwithDetailDto
    {
        public required string ProductName { get; set; }
        public double Price { get; set; }
        public required Uri Images { get; set; }
        public required string CategoryName { get; set; }
        public ICollection<Get_verProductDetailDto> ProductDetail { get; set; }
    }
}
