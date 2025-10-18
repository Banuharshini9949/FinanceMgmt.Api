using Microsoft.AspNetCore.Mvc;

namespace FinanceMgmt.Api.Controllers
{
    [ApiController]
    [Route("/")]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("FinanceMgmt.Api is running!");
        }
    }
}

