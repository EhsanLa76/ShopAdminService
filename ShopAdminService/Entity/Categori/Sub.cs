namespace ShopAdminService.Entity.Categori
{
    public class Sub
    {
        public Guid SubId { get; set; } = Guid.NewGuid();
        public required string Text { get; set; }
        public ICollection<Category> SubCat1 { get; set; }
        public ICollection<Category>? SubCat2 { get; set; }
        public ICollection<Category>? SubCat3 { get; set; }
    }
}
