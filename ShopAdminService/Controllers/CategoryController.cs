using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopAdminService.Models.DtoModel.CategoryDto;
using ShopAdminService.Repositoreis.CategoryRep;

namespace ShopAdminService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICat cat;
        public CategoryController(ICat cat)
        {
            this.cat = cat;
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody]AddCategorDto AddCategory) 
        {
            var result = await cat.AddCategory(AddCategory);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCategoriesList(string? text)
        {
            var result = await cat.getCategories(text);
            return Ok(result);
        }
    }
}
