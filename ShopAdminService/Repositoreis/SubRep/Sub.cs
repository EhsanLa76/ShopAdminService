using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ShopAdminService.Context;
using ShopAdminService.Entity.Categori;
using ShopAdminService.Models.DtoModel;

namespace ShopAdminService.Repositoreis.SubRep
{
    public class Sub : ISub
    {
        private readonly ApplicationContext context;
        private readonly IMapper mapper;
        private readonly ILogger logger;

        public Sub(ApplicationContext context, IMapper mapper, ILogger logger)
        {
            this.context = context;
            this.mapper = mapper;
            this.logger = logger;
        }

        public async Task<IResult> addSub(SubDto tesxt)
        {
            try
            {
                var mapData = mapper.Map<ShopAdminService.Entity.Categori.Sub>(tesxt);
                await context.Sub.AddAsync(mapData);
                await context.SaveChangesAsync();

                return TypedResults.Ok();

            } catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }

        public async Task<ICollection<GetSubDto>> GetSubList()
        {
            var data = await context.Sub.ToListAsync();
            return mapper.Map<ICollection<GetSubDto>>(data);
        }

        public async Task<IResult> updateSub(Guid SubId, SubDto text)
        {
            try
            {
                var data = await context.Sub.FirstOrDefaultAsync(a => a.SubId == SubId);

                if (data != null) 
                {
                    var mapData = mapper.Map(text, data);
                    context.Sub.Update(mapData);
                    await context.SaveChangesAsync();

                    return TypedResults.Ok();
                }
                return TypedResults.NotFound();
            }catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }
    }
}
