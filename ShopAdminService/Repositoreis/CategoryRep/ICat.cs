using ShopAdminService.Models.DtoModel.CategoryDto;

namespace ShopAdminService.Repositoreis.CategoryRep
{
    public interface ICat
    {
        Task<IResult> AddCategory(AddCategorDto AddCategory);
        Task<IResult> UpdateCategory(Guid CategoryId, AddCategorDto categorDto);
        Task<ICollection<GetCategoryDto>> getCategories(string? text);
    }
}
