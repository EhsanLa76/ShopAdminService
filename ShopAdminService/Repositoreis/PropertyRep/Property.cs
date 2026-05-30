using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ShopAdminService.Context;
using ShopAdminService.Entity.Product.Property;
using ShopAdminService.Models.DtoModel.ProductPropertyDto;

namespace ShopAdminService.Repositoreis.PropertyRep
{
    public class Property : IProperty
    {

        private readonly ApplicationContext context;
        private readonly IMapper mapper;
        private readonly ILogger<Property> logger;

        public Property(ApplicationContext context, IMapper mapper, ILogger<Property> logger)
        {
            this.context = context;
            this.mapper = mapper;
            this.logger = logger;
        }

        public async Task<IResult> AddPropertyProduct(AddProductPropertyDto DtoModel)
        {
            try
            {
                var chckeExist = await context.ProductProperty.FirstOrDefaultAsync(a=>a.Text.Contains(DtoModel.Text));

                if(chckeExist != null)
                    return TypedResults.BadRequest();
                
                var mapData = mapper.Map<ProductProperty>(DtoModel);
                var ehsan = mapData;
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
