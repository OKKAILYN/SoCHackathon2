using Microsoft.AspNetCore.Mvc;
using SoCHackathon2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoCHackathon.Models;

namespace SoCHackathon2.Controllers
{
    public class UserRegistrationController : Controller
    {
        private readonly UserContext databaseConnection;

        public UserRegistrationController (UserContext context)
        {
            databaseConnection = context;
        }

        public IActionResult ThankYou()
        {
            return View();
        }

        public IActionResult WelcomeBack()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string username, string password)
        {
            var currentUser = databaseConnection.tblUser.FirstOrDefault(x => x.Email == email 
            && x.Username == username && x.Password == password);

            if (currentUser != null)
            {
                return RedirectToAction("WelcomeBack");
            }

            else
            {
                ViewBag.ErrorMessage = "Invalid login.";
                return View();
            }
        }

        public IActionResult CreateAccount()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateAccount(User newUser)
        {
            //add the user to the database
            if(ModelState.IsValid)
            {
                databaseConnection.Add(newUser); 
                databaseConnection.SaveChanges();
                return RedirectToAction("ThankYou"); //calls the thankyou action result
            }
            //if theres an issue with adding a new user and something is not valid
            return View();
        }
    }
}
