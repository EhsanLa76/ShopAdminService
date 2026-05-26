namespace ShopAdminService.Models.DtoModel.CategoryDto
{
    public class AddCategorDto
    {
        public required string Text { get; set; }
        public Guid SubId1 { get; set; }
        public Guid? SubId2 { get; set; }
        public Guid? SubId3 { get; set; }
    }
}
