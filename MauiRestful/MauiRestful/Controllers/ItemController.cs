using MauiRestful.Models;
using MauiRestful.DataAccess;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MauiRestful.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<Item> Get()
        {
            return new ItemData().GetItems();
        }

        [HttpPost]
        public void Post([FromBody] Item value)
        {
            var id = new ItemData();
            id.SaveItem(value);
        }
    }
}
