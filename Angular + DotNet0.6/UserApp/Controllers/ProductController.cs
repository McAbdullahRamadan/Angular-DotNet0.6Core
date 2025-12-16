using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserApp.Context;
using UserApp.Models;

namespace UserApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _authContext;
        [HttpGet("GetProduct")]
        public async Task<ActionResult<Products>> GetAllProduct()
        {
            return Ok(await _authContext.product.ToListAsync());
        }


    }
}
