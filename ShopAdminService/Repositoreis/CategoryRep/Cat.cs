using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ShopAdminService.Context;
using ShopAdminService.Entity.Categori;
using ShopAdminService.Models.DtoModel.CategoryDto;

namespace ShopAdminService.Repositoreis.CategoryRep
{
    public class Cat : ICat
    {
        private readonly ApplicationContext context;
        private readonly IMapper mapper;
        private readonly ILogger<Cat> logger;

        public Cat(ApplicationContext context, IMapper mapper, ILogger<Cat> logger)
        {
            this.context = context;
            this.mapper = mapper;
            this.logger = logger;
        }
        public async Task<IResult> AddCategory(AddCategorDto AddCategory)
        {
            try
            {
                var mapData = mapper.Map<Category>(AddCategory);
                await context.Category.AddAsync(mapData);

                await context.SaveChangesAsync();

                return TypedResults.Ok();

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
