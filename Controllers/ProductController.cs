using Microsoft.AspNetCore.Mvc;

namespace Practice1.Controllers
{
    public class ProductController : Controller
    {
        public string Index()
        {
            return "This is Product : Index";
        }


        public string Details()
        {
            return "This is Product : Details";
        }
    }
}
