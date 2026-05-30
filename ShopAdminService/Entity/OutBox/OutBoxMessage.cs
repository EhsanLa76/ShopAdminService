using ShopAdminService.MessagingBus;

namespace ShopAdminService.Entity.OutBox
{
    public class OutBoxMessage: BaseMessage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Topic { get; set; }
        public string Value { get; set; }
        public byte Status { get; set; } = 0;
        public int Attempts { get; set; } = 0;
        public DateTime NextAttemptAt { get; set; } = DateTime.Now;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
