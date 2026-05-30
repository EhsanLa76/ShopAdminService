using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopAdminService.Models.DtoModel.ProductPropertyDto;
using ShopAdminService.Repositoreis.PropertyRep;

namespace ShopAdminService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly IProperty property;
        public PropertyController(IProperty property)
        {
            this.property = property;
        }

        [HttpGet("GetPropertyby/{CategoryId}")]
        public async Task<IActionResult> getPropertyByCategoryId(Guid CategoryId) 
        {
            var resukt = await property.GetProductPropertiesWithCatId(CategoryId);
            return Ok(resukt);
        }

        [HttpPost]
        public async Task<IActionResult> AddProperty([FromBody] AddProductPropertyDto DtoModel)
        {
            var result = await property.AddPropertyProduct(DtoModel);
            return Ok(result);
        }
    }
}
