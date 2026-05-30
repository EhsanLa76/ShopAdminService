namespace ShopAdminService.Models.DtoModel.ProductPropertyDto
{
    public class AddProductPropertyDto
    {
        public required string Text { get; set; }
        public bool? isPart { get; set; }
        public ICollection<PropertyCategoryDto>? PropertyCategory { get; set; }
    }
}
