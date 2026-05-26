using ShopAdminService.Models.DtoModel.ProductDto;

namespace ShopAdminService.Repositoreis.ProductRep
{
    public interface IProductRe
    {
        Task<IResult> AddProduct(ProductDto product);
        Task<IResult> UpdateProduct(Guid ProductId, ProductDto product);
        Task<IResult> AddProductedtail(Guid ProductId, AddProductDetailDto detailDto);

        Task<IResult> UpdateProductedtail(Guid Id, ProductDtailDto productDtailDto);
        Task<ICollection<GetProductDto>> getProductList(string? ProductName);

        Task<GetProductwithDetailDto> GetProductWithDetail(Guid ProductId);
    }
}
