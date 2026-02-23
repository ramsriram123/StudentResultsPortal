using Microsoft.AspNetCore.Mvc;
using StudentResultsPortal.Models;

namespace StudentResultsPortal.Controllers
{
    public class AccountController : Controller
    {
        AppDb _db = new AppDb();

        // LOGIN PAGE
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _db.Users
                .FirstOrDefault(u =>
                    u.Username == username &&
                    u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid Login";
                return View();
            }

            if (user.Role == "Admin")
                return RedirectToAction("AddStudent", "Admin");

            if (user.Role == "Student")
            {
                var result = _db.Result
                    .Where(r => r.RollNo == user.RollNo)
                    .ToList();

                if (!result.Any())
                    return RedirectToAction("ResultNotFound");

                return View("~/Views/Student/Result.cshtml", result);
            }

            return View();
        }


        //    // FALLBACK
        //    return RedirectToAction("Login");
        //}

        [HttpGet]
        // REGISTER
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            if (model.Role=="Admin")
            {
                model.Role = "Admin";

                _db.Users.Add(model);
                _db.SaveChanges();
            }
            if (model.Role == "Student")
            {
                model.Role = "Student";

                _db.Users.Add(model);
                _db.SaveChanges();
            }


            return RedirectToAction("Login");
        }

        public IActionResult ResultNotFound()
        {
            return View();
        }
    }
}
