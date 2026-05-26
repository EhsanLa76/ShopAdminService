namespace ShopAdminService.Entity.Product.Property
{
    public class ProductProperty
    {
        public required Guid ProductPropertyId
        {
            get; set;
        } = Guid.NewGuid();
        public required string Text { get; set; }
        public required bool isActive { get; set; } = true;
        public bool isPart { get; set; } = false;
        public ICollection<PropertyCategory> PropertyCategory { get; set; }
        public required ICollection<ProductDetail> Details { get; set; }
    }
}
