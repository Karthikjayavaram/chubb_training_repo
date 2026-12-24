using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {

            //ViewData["Name"] = "Rahul";
            //ViewBag.Course = "Cmoputers";
            //TempData["Message"] = "Student Registred successfully";

            Students stu = new Students
            {
                Id = 101,
                Name = "x",
                Course = "z",
                Marks = 88
            };

            return View(stu);

            //return RedirectToAction("Details");
        }

        public IActionResult Details()
        {
            return View();
        }
        public IActionResult FirstName()
        {
            return View();
        }

        public IActionResult LastName()
        {
            return View();
        }
    }
}
