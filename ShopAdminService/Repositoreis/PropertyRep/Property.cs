using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ShopAdminService.Context;
using ShopAdminService.Entity.Product.Property;
using ShopAdminService.MessagingBus;
using ShopAdminService.MessagingBus.RMqModels;
using ShopAdminService.Models.DtoModel.ProductPropertyDto;
using ShopAdminService.Repositoreis.OutBoxPatternRep;
using System.IO.Pipelines;

namespace ShopAdminService.Repositoreis.PropertyRep
{
    public class Property : IProperty
    {

        private readonly ApplicationContext context;
        private readonly IMapper mapper;
        private readonly ILogger<Property> logger;
        private readonly IOutboxRep outbox;
        private readonly RabbitMqConfiguaration config;

        public Property(ApplicationContext context, IOutboxRep outbox, IMapper mapper,IOptions<RabbitMqConfiguaration> config, ILogger<Property> logger)
        {
            this.context = context;
            this.mapper = mapper;
            this.logger = logger;
            this.outbox = outbox;
            this.config = config.Value;
        }

        public async Task<IResult> AddPropertyProduct(AddProductPropertyDto DtoModel)
        {
            try
            {
                var checkExist = await context.ProductProperty.FirstOrDefaultAsync(a=>a.Text.Contains(DtoModel.Text));

                if(checkExist != null)
                    return TypedResults.BadRequest();
                
                var mapData = mapper.Map<ProductProperty>(DtoModel);

                //RoutingKy and Message procces using OutBox Pattern
                var RoutingKey = config.ProductProperty_Add_Topic;

                var PropertyRMqMessage = new PropertyRMqModel
                {
                    ProductPropertyId = mapData.ProductPropertyId,
                    Text = mapData.Text,
                    IsActive = mapData.isActive
                };

                var json = JsonConvert.SerializeObject(PropertyRMqMessage);

                await context.ProductProperty.AddAsync(mapData);

                //After successfully committing the property to the database,
                //the service prepares the event payload and publishes it to the message bus.

                var sendResult = await outbox.Addoutbox(RoutingKey, json);

                if(sendResult)
                    await context.SaveChangesAsync();


                return TypedResults.Ok();

            }catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }

        public async Task<IResult> DeActivePropertyProduct(Guid Id)
        {
            try
            {
                var FindProperty = await context.ProductProperty.FindAsync(Id);

                if (FindProperty == null)
                    return TypedResults.NotFound();

                FindProperty.isActive = false;
                await context.SaveChangesAsync();

                return TypedResults.Ok();

            }catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }

        public async Task<ICollection<ProductPropertyDto>> GetProductProperties(string? name)
        {
            var PropertyList = context.ProductProperty.AsQueryable();

            if (name is not null)
                PropertyList.Where(a => a.Text == name);

            return mapper.Map<ICollection<ProductPropertyDto>>(PropertyList);
        }

        public async Task<ICollection<ProductPropertyDto>> GetProductPropertiesWithCatId(Guid CategoryId)
        {
            var PropertyList = await context.PropertyCategory
                .Include(a=>a.ProductProperty)
                .Where(a=>a.CategoryId == CategoryId)
                .Select(a=>a.ProductProperty)
                .ToListAsync();

            return mapper.Map<ICollection<ProductPropertyDto>>(PropertyList);
        }

        public async Task<IResult> UpdatePropertyProduct(Guid Id, UpdateProductPropertyDto DtoModel)
        {
            try
            {
                var FindProperty = await context.ProductProperty.FindAsync(Id);
                
                if(FindProperty == null)
                    return TypedResults.NotFound();

                var mapData = mapper.Map(DtoModel, FindProperty);
                context.ProductProperty.Update(mapData);

                var RoutingKey = config.ProductProperty_Update_Topic;

                var PropertyRMqMessage = new PropertyRMqModel
                {
                    ProductPropertyId = mapData.ProductPropertyId,
                    Text = mapData.Text,
                    IsActive = mapData.isActive
                };

                var json = JsonConvert.SerializeObject(PropertyRMqMessage);

                var sendResult = await outbox.Addoutbox(RoutingKey, json);

                if (sendResult)
                {
                    await context.SaveChangesAsync();
                    return TypedResults.Ok();
                }

                return TypedResults.BadRequest();
                
            }
            catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }
    }
}
