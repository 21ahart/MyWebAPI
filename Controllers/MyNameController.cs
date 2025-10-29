using Microsoft.AspNetCore.Mvc;

namespace MyWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MyNameController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetName()
        {
            var response = new { Name = "Aiden Hartranft" };
            return Ok(response);
        }
    }
}