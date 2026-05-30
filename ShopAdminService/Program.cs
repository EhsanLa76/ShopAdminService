using Microsoft.EntityFrameworkCore;
using ShopAdminService.Context;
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
