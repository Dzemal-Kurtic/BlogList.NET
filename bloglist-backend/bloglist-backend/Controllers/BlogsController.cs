using bloglist_backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace bloglist_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController : ControllerBase
    {
        private Blog[] blogs => [ new Blog()
                {
                    Id = 1,
                    Title ="First title",
                    Author = "First author",
                    Url = "http:/url1"
                },
                 new Blog()
                {
                    Id  =2,
                    Title ="Second title",
                    Author = "Second author",
                    Url = "http:/url2"
                },];
        private readonly ILogger<BlogsController> _logger;
        public BlogsController(ILogger<BlogsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        [ResponseCache(Location = ResponseCacheLocation.Any, Duration = 60)]
        public IEnumerable<Blog> Get()
        {
            return blogs;
        }
    }
}
