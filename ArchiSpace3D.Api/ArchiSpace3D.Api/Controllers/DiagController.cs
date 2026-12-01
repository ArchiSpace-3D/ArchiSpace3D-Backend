using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Arquitecto")]
    public class DiagController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public DiagController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet]
        public IActionResult Get()
        {
            if (!_env.IsDevelopment())
                return NotFound();

            return Ok(new
            {
                Status = "ok",
                Env = _env.EnvironmentName
            });
        }
    }
}
