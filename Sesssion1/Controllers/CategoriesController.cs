using Microsoft.AspNetCore.Mvc;
using Sesssion1.Data;

namespace Sesssion1.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        public ViewResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index", categories);
        }

        public ViewResult Details(int id)
        {
            var categories = context.Categories.Find(id);
            return View("Details", categories);
        }
    }
}
