using Microsoft.AspNetCore.Mvc;

namespace ReproConsumesOverrideOpenApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FormController : ControllerBase
    {
        [HttpPut()]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file)
        {
            return Ok(file.FileName);
        }
    }
}
