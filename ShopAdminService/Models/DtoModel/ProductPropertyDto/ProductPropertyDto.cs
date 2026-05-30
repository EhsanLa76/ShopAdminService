namespace ShopAdminService.Models.DtoModel.ProductPropertyDto
{
    public class ProductPropertyDto
    {
        public required Guid ProductPropertyId
        {
            get; set;
        }
        public required string Text { get; set; }
        public bool? isPart { get; set; }
       // public ICollection<PropertyCategoryDto>? PropertyCategory { get; set; }
    }
}
