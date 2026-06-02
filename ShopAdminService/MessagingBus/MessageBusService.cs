
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using ShopAdminService.Entity.OutBox;
using ShopAdminService.Repositoreis.OutBoxPatternRep;

namespace ShopAdminService.MessagingBus
{
    public class MessageBusService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly RabbitMqConfiguaration config;
        private IConnection _connection;
        private IChannel _channel;

        public MessageBusService(IServiceScopeFactory scopeFactory,IOptions<RabbitMqConfiguaration> config, IConnection connection, IChannel channel)
        {
            _scopeFactory = scopeFactory;
            this.config = config.Value;
            _connection = connection;
            _channel = channel;
        }


        public async Task<bool> SendMessage(string message, string routingKey)
        {
            try
            {
                var body = System.Text.Encoding.UTF8.GetBytes(message);

                var properties = new BasicProperties
                {
                    Persistent = true
                };

                await _channel.BasicPublishAsync(
                    exchange: config.Exchange_Name,
                    routingKey: routingKey,
                    body: body,
                    mandatory: false,
                    basicProperties: properties);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SendMessage Error: {ex.Message}");
                return false;
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {

                List<OutBoxMessage> pending = new List<OutBoxMessage>();

                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var repo = scope.ServiceProvider.GetRequiredService<IOutboxRep>();

                    pending = await repo.GetPendingMessagesAsync();

                    foreach (var message in pending)
                    {
                        bool success = await SendMessage(message.Value, message.Topic);

                        if (success)
                        {
                            await repo.MarkAsSentAsync(message);
                            Console.WriteLine("sended");
                        }

                        else
                            await repo.IncrementAttemptAsync(message, TimeSpan.FromSeconds(3));
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"OutboxService Error: {ex.Message}");
                }

                int sleep = pending.Any() ? 2000 : 60000;
                await Task.Delay(sleep, stoppingToken); 
            }
        }
    }
}
