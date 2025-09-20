using Microsoft.AspNetCore.Mvc;
using MinimalConnect.Data;

namespace MinimalToConnectToSQLServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HouseController : ControllerBase
    {
        private readonly MinToConnectDbContext _context;

        public HouseController(MinToConnectDbContext context)
        { 
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllHouses()
        {
            var result = _context.Houses;

            return Ok(result);
        }
    }
}
