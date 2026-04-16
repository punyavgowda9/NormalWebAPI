using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NormalWebAPI.Services;
namespace NormalWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IBrandService brandService;
        public BrandController(IBrandService brandSevice)
        {
            this.brandService = brandSevice;
        }
        [HttpGet]
        public async Task<IActionResult>GetAllBrands()
        {
            var brands=await brandService.GetAllBrands();
            return Ok(brands);
        }
    }
}
