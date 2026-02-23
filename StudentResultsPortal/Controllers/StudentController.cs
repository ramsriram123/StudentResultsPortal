using Microsoft.AspNetCore.Mvc;
using StudentResultsPortal.Models;
using System.Linq;

namespace StudentResultsPortal.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDb _db;

        public StudentController()
        {
            _db = new AppDb(); // Or use Dependency Injection: public StudentController(AppDb db) { _db = db; }
        }

        // The main landing page after a student logs in
        public IActionResult Dashboard(string rollNo)
        {
            // We pass the RollNo via ViewBag to keep it available for the search form
            ViewBag.RollNo = rollNo;

            // Get student details to show a welcome message
            var student = _db.Students.FirstOrDefault(s => s.RollNo == rollNo);
            return View(student);
        }

        [HttpPost]
        public IActionResult ViewResult(string rollNo, int year)
        {
            // Fetch the specific result based on Roll Number and selected Year
            var result = _db.Result.FirstOrDefault(r => r.RollNo == rollNo && r.Year == year);

            if (result == null)
            {
                TempData["Error"] = $"No record found for Roll No {rollNo} in Year {year}.";
                return RedirectToAction("Dashboard", new { rollNo });
            }

            return View(result);
        }
    }
}