using Microsoft.EntityFrameworkCore;
using ShopAdminService.Context;
using ShopAdminService.Entity.OutBox;

namespace ShopAdminService.Repositoreis.OutBoxPatternRep
{
    public class OutboxRep: IOutboxRep
    {
        private readonly ApplicationContext context;
        public OutboxRep(ApplicationContext context)
        {
            this.context = context;
        }

        public async Task<bool> Addoutbox(string topic, string value)
        {
            try
            {
                var outbox = new OutBoxMessage
                {
                    Topic = topic,
                    Value = value,
                };
                await context.OutBoxMessage.AddAsync(outbox);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<OutBoxMessage>> GetPendingMessagesAsync(int maxAttempts = 5)
        {
            var RESULT = await context.Set<OutBoxMessage>()
                .Where(m => m.Status == 0 && m.Attempts < maxAttempts && m.NextAttemptAt <= DateTime.Now)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();

            return RESULT;
        }

        public async Task IncrementAttemptAsync(OutBoxMessage message, TimeSpan retryDelay)
        {
            message.Attempts++;
            message.NextAttemptAt = DateTime.Now.Add(retryDelay);
            context.Set<OutBoxMessage>().Update(message);
            await context.SaveChangesAsync();
        }

        public async Task MarkAsSentAsync(OutBoxMessage message)
        {
            message.Status = 1;
            context.Set<OutBoxMessage>().Update(message);
            await context.SaveChangesAsync();
        }
    }
}
