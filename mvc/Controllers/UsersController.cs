
using Microsoft.AspNetCore.Mvc;

namespace mvc.Controllers
{
    public class UsersController:Controller
    {
        public ViewResult GetAll()
        {
            List<string> users = new List<string>() 
            { 
             "tariq","anas","eman","duha","aya","abd"
            };
            return View("Index",users);
        }
    }
}
