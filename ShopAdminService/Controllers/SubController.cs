using Microsoft.AspNetCore.Mvc;
using ShopAdminService.Models.DtoModel;
using ShopAdminService.Repositoreis.SubRep;

namespace ShopAdminService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SubController : ControllerBase
    {
        private readonly ISub sub;
        public SubController(ISub sub)
        {
            this.sub = sub;
        }
        [HttpPost]
        public async Task<IActionResult> AddSub([FromBody]SubDto tesxt) 
        {
            var result = await sub.addSub(tesxt);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> EditSub(Guid SubId,[FromBody] SubDto tesxt) 
        {
            var result = await sub.updateSub(SubId, tesxt);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> getSubList()
        {
            var result = await sub.GetSubList();
            return Ok(result);
        }
    }
}
