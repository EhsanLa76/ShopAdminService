using AutoMapper;
using ShopAdminService.Context;
using ShopAdminService.Entity.Product.Property;
using ShopAdminService.Models.DtoModel.ProductPropertyDto;

namespace ShopAdminService.Repositoreis.PropertyRep
{
    public class Property : IProperty
    {

        private readonly ApplicationContext context;
        private readonly IMapper mapper;
        private readonly ILogger logger;

        public Property(ApplicationContext context, IMapper mapper, ILogger logger)
        {
            this.context = context;
            this.mapper = mapper;
            this.logger = logger;
        }

        public async Task<IResult> AddPropertyProduct(ProductPropertyDto DtoModel)
        {
            try
            {
                var chckeExist = await context.ProductProperty.FindAsync(DtoModel.Text);

                if(chckeExist == null)
                    return TypedResults.NotFound();
                
                var mapData = mapper.Map<ProductProperty>(DtoModel);
                await context.ProductProperty.AddAsync(mapData);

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

        public async Task<IResult> UpdatePropertyProduct(Guid Id, UpdateProductPropertyDto DtoModel)
        {
            try
            {
                var FindProperty = await context.ProductProperty.FindAsync(Id);
                
                if(FindProperty == null)
                    return TypedResults.NotFound();

                var mapData = mapper.Map(DtoModel, FindProperty);
                context.ProductProperty.Update(mapData);
                await context.SaveChangesAsync();

                return TypedResults.Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }
    }
}
