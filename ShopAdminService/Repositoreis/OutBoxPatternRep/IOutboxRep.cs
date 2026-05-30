using ShopAdminService.Entity.OutBox;

namespace ShopAdminService.Repositoreis.OutBoxPatternRep
{
    public interface IOutboxRep
    {
        Task<bool> Addoutbox(string topic, string value);
        Task<List<OutBoxMessage>> GetPendingMessagesAsync(int maxAttempts = 5);
        Task MarkAsSentAsync(OutBoxMessage message);
        Task IncrementAttemptAsync(OutBoxMessage message, TimeSpan retryDelay);
    }
}
