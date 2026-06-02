namespace ShopAdminService.MessagingBus.RMqModels
{
    public class PropertyRMqModel: BaseMessage
    {
        public required Guid ProductPropertyId
        {
            get; set;
        }
        public required string Text { get; set; }
        public required bool IsActive { get; set; }
    }
}
