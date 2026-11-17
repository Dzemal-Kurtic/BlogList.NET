using bloglist_backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace bloglist_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController : ControllerBase
    {
        private readonly ILogger<BlogsController> _logger;
        public BlogsController(ILogger<BlogsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IEnumerable<Blog> Get()
        {
            return new[]
            {
                new Blog()
                {
                    Title ="First title",
                    Author = "First author",
                    Url = "http:/url1"
                },
                 new Blog()
                {
                    Title ="Second title",
                    Author = "Second author",
                    Url = "http:/url2"
                },
            };
        }
    }
}
