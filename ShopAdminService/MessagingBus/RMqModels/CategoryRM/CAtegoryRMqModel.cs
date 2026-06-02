namespace ShopAdminService.MessagingBus.RMqModels.CategoryRM
{
    public class CAtegoryRMqModel: BaseMessage
    {
        public Guid PrCategoryId { get; set; }
        public required string Text { get; set; }
    }
}
