namespace ShopAdminService.Models.DtoModel.CategoryDto
{
    public class GetCategoryDto
    {
        public Guid CategoryId { get; set; }
        public required string Text { get; set; }
    }
}
