using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using ShopAdminService.Context;
using ShopAdminService.MessagingBus;
using ShopAdminService.Repositoreis.CategoryRep;
using ShopAdminService.Repositoreis.OutBoxPatternRep;
using ShopAdminService.Repositoreis.ProductRep;
using ShopAdminService.Repositoreis.PropertyRep;
using ShopAdminService.Repositoreis.SubRep;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AspIdentityConnection")));



builder.Services.AddScoped<ISub, Sub>();
builder.Services.AddScoped<IProperty, Property>();
builder.Services.AddScoped<ICat, Cat>();
builder.Services.AddScoped<IProductRe, ProductRe>();
builder.Services.AddScoped<IOutboxRep, OutboxRep>();


builder.Services.AddAutoMapper(cfg => cfg.AddProfile<ShopAdminService.Mapper.AutoMapper>());


builder.Services.AddHostedService<MessageBusService>();

builder.Services.AddSingleton<IConnection>(sp =>
{
    var config = sp.GetRequiredService<IOptions<RabbitMqConfiguaration>>().Value;

    var factory = new ConnectionFactory
    {
        HostName = config.Hostname,
        Port = 5672,
        UserName = "guest",
        Password = "guest",
        AutomaticRecoveryEnabled = true,
        NetworkRecoveryInterval = TimeSpan.FromSeconds(5),
        RequestedHeartbeat = TimeSpan.FromSeconds(30)
    };

    // اینجا sync کردن مشکلی ندارد
    return factory.CreateConnectionAsync().GetAwaiter().GetResult();
});

builder.Services.AddSingleton<IChannel>(sp =>
{
    var connection = sp.GetRequiredService<IConnection>();

    var channel = connection.CreateChannelAsync().GetAwaiter().GetResult();

    channel.ExchangeDeclareAsync(
        exchange: builder.Configuration["RabbitMq:Exchange_Name"],
        type: ExchangeType.Topic,
        durable: true,
        autoDelete: false
    ).GetAwaiter().GetResult();

    return channel;
});


builder.Services.AddSingleton<IConnectionFactory>(_ =>
    new ConnectionFactory
    {
        Uri = new Uri(builder.Configuration["RabbitMQConnection"]!)
    }
);


builder.Services.Configure<RabbitMqConfiguaration>(builder.Configuration.GetSection("RabbitMq"));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
