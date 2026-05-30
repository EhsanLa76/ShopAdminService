using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ShopAdminService.Context;
using ShopAdminService.Entity.Product;
using ShopAdminService.Models.DtoModel.ProductDto;

namespace ShopAdminService.Repositoreis.ProductRep
{
    public class ProductRe : IProductRe
    {
        private readonly ApplicationContext context;
        private readonly IMapper mapper;
        private readonly ILogger<ProductRe> logger;

        public ProductRe(ApplicationContext context, IMapper mapper, ILogger<ProductRe> logger)
        {
            this.context = context;
            this.mapper = mapper;
            this.logger = logger;
        }
        public async Task<IResult> AddProduct(ProductDto product)
        {
            try
            {
                var mapData = mapper.Map<ProductEnt>(product);
                await context.ProductEnt.AddAsync(mapData);

                await context.SaveChangesAsync();

                return TypedResults.Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }

        public async Task<IResult> AddProductedtail(Guid ProductId, AddProductDetailDto detailDto)
        {
            try
            {
                var ProductExsit = await context.ProductEnt.FirstOrDefaultAsync(a => a.ProductId == ProductId);

                if (ProductExsit == null)
                    return TypedResults.NotFound();

                else if (ProductExsit.ProductDetail != null)
                    return TypedResults.BadRequest();

                var mapData = mapper.Map(detailDto, ProductExsit);
                context.ProductEnt.UpdateRange(mapData);

                await context.SaveChangesAsync();

                return TypedResults.Ok();

            }
            catch (Exception ex) 
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }

        public async Task<ICollection<GetProductDto>> getProductList(string? ProductName)
        {
            var ProductList = context.ProductEnt.AsQueryable();

            if (ProductName != null)
                ProductList.Where(a => a.ProductName.Contains(ProductName));

            return mapper.Map<ICollection<GetProductDto>>(ProductList);
        }

        public async Task<GetProductwithDetailDto> GetProductWithDetail(Guid ProductId)
        {
            var Product = await context.ProductEnt.
                 Where(a => a.ProductId == ProductId)
                .Include(a => a.ProductDetail)
                    .ThenInclude(b => b.Property)
                .Include(a => a.ProductDetail)
                    .ThenInclude(b => b.Part)
                .FirstOrDefaultAsync();

            return mapper.Map<GetProductwithDetailDto>(Product);
        }

        public async Task<IResult> UpdateProduct(Guid ProductId, ProductDto product)
        {
            try
            {
                var ProductExsit = await context.ProductEnt.FirstOrDefaultAsync(a => a.ProductId == ProductId);

                if (ProductExsit == null)
                    return TypedResults.NotFound();

                var mapData = mapper.Map(product, ProductExsit);

                context.ProductEnt.Update(mapData);
                await context.SaveChangesAsync();

                return TypedResults.Ok();

            }
            catch (Exception ex) 
            {
                logger.LogError(ex.ToString());
                return TypedResults.BadRequest();
            }
        }

        public async Task<IResult> UpdateProductedtail(Guid Id, ProductDtailDto productDtailDto)
        {
            try
            {
                var findDetail = await context.ProductDetail.FirstOrDefaultAsync(a => a.Id == Id);

                if (findDetail == null)
                    return TypedResults.NotFound();

                var mapData = mapper.Map(productDtailDto, findDetail);

                context.ProductDetail.Update(mapData);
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
