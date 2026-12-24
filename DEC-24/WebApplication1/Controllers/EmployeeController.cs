using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            //ViewData["Name"] = "Karhtik";
            //ViewData["Age"] = 21;
            //ViewData["Course"] = "ComputerScience";
            //ViewData["Marks"] = 88;

            //List<String> ls = new List<String>() { 
            //  "Rahul","Karthik","Santosh","Lakshman","Likith"
            //};

            //ViewData["Students"] = ls;

            //ViewBag.Name = "Karhtik";
            //ViewBag.Age = 21;
            //ViewBag.Course = "ComputerScience";
            //ViewBag.Marks = 88;

            List<String> ls = new List<String>()
            {
             "Rahul","Karthik","Santosh","Lakshman","Likith"
            };

            ViewBag.Students = ls;
            return View();

        }
        public IActionResult Department()
        {
            return View();
        }
        public IActionResult Salary()
        {
            return View();
        }
    }
}
