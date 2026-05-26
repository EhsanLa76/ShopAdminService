using ShopAdminService.Models.DtoModel.ProductPropertyDto;

namespace ShopAdminService.Repositoreis.PropertyRep
{
    public interface IProperty
    {
        Task<IResult> AddPropertyProduct(ProductPropertyDto DtoModel);
        Task<IResult> UpdatePropertyProduct(Guid Id, UpdateProductPropertyDto DtoModel);
        Task<ICollection<ProductPropertyDto>> GetProductProperties(string? name);
        Task<IResult> DeActivePropertyProduct(Guid Id);
    }
}
