using Microsoft.AspNetCore.Mvc;

namespace MVC1.Controllers
{
    public class ProductController : Controller
    {

        /*
        public ContentResult Index()
        {
            /*ContentResult result = new ContentResult()
            {
                Content = "<h1>hell</h1>",
                StatusCode= 200,
                ContentType= "text/html"

            }; 
            return result;
            
            return Content("<h1>hello</h1>", "text/html");
            
        [HttpGet("produc/test")]
        public IActionResult TestRouting()
        {
            return Json("hello from test");
        }
        */
        /*
        public IActionResult Testrouting(int id,  string name)
        {
            return Json($"helllooo id={id}, name={name}");
        }
        */
        /*
        public IActionResult Getbyid([FromQuery]int id, [FromQuery (Name ="id2")]int anotherid)
        {
            return Json(new {id=id, anotherid=anotherid});
        }
        */
        public IActionResult Getbtid(int[] ids)
        {
            return Json(new { ids });
        }
        }
    }

