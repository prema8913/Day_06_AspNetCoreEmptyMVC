using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreEmptyMVC.Controllers
{
    public class DepartmentController : Controller
    {
        public IActionResult Index()
        {
            return View(); // This will look for Views/Department/Index.cshtml
        }

        public IActionResult GetDepartment()
        {
            ViewBag.DepartmentName = "Training";
            return View("DepartmentDetails");
        }

        public IActionResult GetDeptById(int id = 2)
        {
            string[] depts = new string[] { "Training", "HR", "Admin", "Payroll" };
            ViewBag.DepartmentName = depts[id];
            return View("DepartmentDetails");
        }
    }
}
