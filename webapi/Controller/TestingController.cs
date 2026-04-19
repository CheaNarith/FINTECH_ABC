using Microsoft.AspNetCore.Mvc;
using FINTECH_PROJECT.Models;
namespace FINTECH_PROJECT.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestingController : ControllerBase
    {
        [HttpPost("gettest")]
        public IActionResult GetTest()
        {
            var list = new List<PRODUCT>
        {
            new() { PRO_ID = 1, PRO_NAME = "Coca Cola", PRICE = 0.99m },
            new() { PRO_ID = 2, PRO_NAME = "Pepsi", PRICE = 0.89m },
            new() { PRO_ID = 3, PRO_NAME = "Sprite", PRICE = 0.79m }
        };
            return Ok(list);
        }

        private class Manifest
        {
        }
    }
}