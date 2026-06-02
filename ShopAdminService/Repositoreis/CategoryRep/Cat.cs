using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ShopAdminService.Context;
using ShopAdminService.Entity.Categori;
using ShopAdminService.MessagingBus;
using ShopAdminService.MessagingBus.RMqModels.CategoryRM;
using ShopAdminService.Models.DtoModel.CategoryDto;
using ShopAdminService.Repositoreis.OutBoxPatternRep;

namespace ShopAdminService.Repositoreis.CategoryRep
{
    public class Cat : ICat
    {
        private readonly ApplicationContext context;
        private readonly IMapper mapper;
        private readonly ILogger<Cat> logger;
        private readonly IOutboxRep outbox;
        private readonly RabbitMqConfiguaration config;


        public Cat(ApplicationContext context, IMapper mapper, ILogger<Cat> logger, IOutboxRep outbox, IOptions<RabbitMqConfiguaration> config)
        {
            this.context = context;
            this.mapper = mapper;
            this.logger = logger;
            this.outbox = outbox;
            this.config = config.Value;
        }
        public async Task<IResult> AddCategory(AddCategorDto AddCategory)
        {
            try
            {
                var mapData = mapper.Map<Category>(AddCategory);
                await context.Category.AddAsync(mapData);


                var CategoryRmqMessage = new CAtegoryRMqModel
                {
                    Text = mapData.Text,
                    PrCategoryId = mapData.CategoryId,
                };

                var RoutingKey = config.Category_Add_Topic;
                var json = JsonConvert.SerializeObject(CategoryRmqMessage);

                var sendResult = await outbox.Addoutbox(RoutingKey, json);

                if (sendResult)
                {
                    await context.SaveChangesAsync();
                    return TypedResults.Ok();
                }

                return TypedResults.BadRequest();

            }catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }

        public async Task<ICollection<GetCategoryDto>> getCategories(string? text)
        {
            var Data = context.Category
               .AsQueryable();

            var mapData = mapper.Map<ICollection<GetCategoryDto>>(Data);

            if (text is not null)
                mapData.Where(a => a.Text.Contains(text));

            return mapData;

        }

        public async Task<IResult> UpdateCategory(Guid CategoryId, AddCategorDto categorDto)
        {
            try
            {
                var FindeCategort = await context.Category
                    .FirstOrDefaultAsync(a => a.CategoryId == CategoryId);

                if (FindeCategort == null)
                    return TypedResults.NotFound();

                var mapData = mapper.Map(categorDto, FindeCategort);
                context.Category.Update(mapData);
                await context.SaveChangesAsync();

                return TypedResults.Ok();

            }catch(Exception ex)
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }
    }
}
