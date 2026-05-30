using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopAdminService.Models.DtoModel.ProductDto;
using ShopAdminService.Repositoreis.ProductRep;
using System.ComponentModel.DataAnnotations;

namespace ShopAdminService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRe producrep;

        public ProductController(IProductRe producrep)
        {
            this.producrep = producrep;
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody]ProductDto product)
        {
            var result = await producrep.AddProduct(product);
            return Ok(result);
        }


        [HttpPost("AddDetail/{ProductId}")]
        public async Task<IActionResult> AddProductDetail(Guid ProductId, [FromBody]AddProductDetailDto detailDto)
        {
            var result = await producrep.AddProductedtail(ProductId, detailDto);
            return Ok(result);
        }


        [HttpPut("updateProduct/{ProductId}")]
        public async Task<IActionResult> UpdateProduct(Guid ProductId,[FromBody] ProductDto product)
        {
            var result = await producrep.UpdateProduct(ProductId, product);
            return Ok(result);
        }



        [HttpPut("UpdateProductDetail/{Id}")]
        public async Task<IActionResult> UpdateProductDetail(Guid Id,[FromBody] ProductDtailDto productDtailDto)
        {
            var result = await producrep.UpdateProductedtail(Id, productDtailDto);
            return Ok(result);
        }


        [HttpGet("GetProductsList")]
        public async Task<IActionResult> GetProductsList(string? ProductName)
        {
            var result = await producrep.getProductList(ProductName);
            return Ok(result);
        }

        [HttpGet("GetDetail/{ProductId}")]
        public async Task<IActionResult> GetProductDetail(Guid ProductId) 
        {
            var result = await producrep.GetProductWithDetail(ProductId);
            return Ok(result);

        }


    }
}
