using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDBContext _db;

        public StudentController(ApplicationDBContext db)
        {
            _db = db;
        }
        // GET: StudentController
        public ActionResult Index()
        {
            IEnumerable<Student> allStudent = _db.Students;

            return View(allStudent);
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Student data)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Add(data);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(data);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var result = _db.Students.Find(id);
            if (result == null)
            {
                return NotFound();
            }
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Student data)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Update(data);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(data);
        }
        public ActionResult Delete(int? id)
        {
            
             if (id == null || id == 0)
            {
                return NotFound();
            }
            var result = _db.Students.Find(id);
            if (result == null)
            {
                return NotFound();
            }
            _db.Students.Remove(result);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }


    }
}
