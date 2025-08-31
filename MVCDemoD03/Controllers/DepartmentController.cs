using Microsoft.AspNetCore.Mvc;
using MVCDemoD03.Context;

namespace MVCDemoD03.Controllers
{
    public class DepartmentController : Controller
    {
        /*------------------------------------------------------------------*/
        // DataBase - Context
        MyContext db = new MyContext();
        /*------------------------------------------------------------------*/
        // Index => Listt All => Main Action => Landing Page
        [HttpGet]
        public IActionResult Index()
        {
            var departments = db.Departments;
            return View(departments);
        }
        /*------------------------------------------------------------------*/
    }
}
