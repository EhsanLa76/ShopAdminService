namespace ShopAdminService.MessagingBus
{
    public class RabbitMqConfiguaration
    {
        public string Hostname { get; set; }
        public string Exchange_Name { get; set; }
        public string ProductProperty_Add_Topic { get; set; }
        public string ProductProperty_Update_Topic { get; set; }
        public string Category_Add_Topic { get; set; }
    }
}
