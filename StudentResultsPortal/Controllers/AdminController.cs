using Microsoft.AspNetCore.Mvc;
using StudentResultsPortal.Models;

namespace StudentResultsPortal.Controllers
{
    public class AdminController : Controller
    {
        AppDb _db = new AppDb();

        // ================= ADD STUDENT =================

        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddStudent(Student data)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Add(data);
                _db.SaveChanges();

                return RedirectToAction("AllStudentsData");
            }

            return View(data);
        }

        // ================= ADD RESULT =================

        [HttpGet]
        public IActionResult AddResult()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddResult(Result result)
        {
            _db.Result.Add(result);
            _db.SaveChanges();

            return RedirectToAction("AllResultData");
        }

        // ================= LIST =================

        public IActionResult AllStudentsData()
        {
            var students = _db.Students.ToList();
            return View(students);
        }

        public IActionResult AllResultData()
        {
            var results = _db.Result.ToList();
            return View(results);
        }
        // ================= EDIT STUDENT =================

        [HttpGet]
        public IActionResult EditStudent(int id)
        {
            var student = _db.Students.Find(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost]
        public IActionResult EditStudent(Student student)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Update(student);
                _db.SaveChanges();

                return RedirectToAction("AllStudentsData");
            }

            return View(student);
        }
        // ================= DELETE STUDENT =================

        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteStudent(int id)
        {
            var student = _db.Students.Find(id);

            if (student != null)
            {
                _db.Students.Remove(student);
                _db.SaveChanges();
            }

            return RedirectToAction("AllStudentsData");
        }
        [HttpGet]
        public IActionResult EditResult(int id)
        {
            var result = _db.Result.Find(id);

            if (result == null)
                return NotFound();

            return View(result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditResult(Result result)
        {
            if (ModelState.IsValid)
            {
                _db.Result.Update(result);
                _db.SaveChanges();

                return RedirectToAction("AllResultData");
            }

            return View(result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteResult(int id)
        {
            var result = _db.Result.Find(id);

            if (result != null)
            {
                _db.Result.Remove(result);
                _db.SaveChanges();
            }

            return RedirectToAction("AllResultData");
        }
    }
}
