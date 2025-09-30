using Microsoft.AspNetCore.Mvc;

namespace Sesssion1.Controllers
{
    public class UsersController : Controller
    {
        public ViewResult GetAll() {


            List<string> users = new List<string>()
        {
            "abd", "Tariq","mohammed","Ahmed"
        };
           
            return View( "Index", users);
        }

        public ViewResult Create() {
            return View( "Create");
        }
    }
}
