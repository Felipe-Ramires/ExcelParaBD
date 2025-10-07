using Microsoft.AspNetCore.Mvc;

namespace ExcelParaBD.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ExcelController : ControllerBase
    {
        private readonly ILogger<ExcelController> _logger;

        public ExcelController(ILogger<ExcelController> logger)
        {
            _logger = logger;
        }

        [Consumes("multipart/form-data")]
        [HttpPost]
        public ActionResult InputFile(IFormFile file)
        {
            return Ok("Funciona");
        }
    }
}
