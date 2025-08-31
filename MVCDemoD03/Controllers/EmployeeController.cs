using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCDemoD03.Context;
using MVCDemoD03.Models;

namespace MVCDemoD03.Controllers
{
    public class EmployeeController : Controller
    {
        /*------------------------------------------------------------------*/
        // DataBase - Context
        MyContext db = new MyContext();
        /*------------------------------------------------------------------*/
        // Index => Listt All => Main Action => Landing Page
        [HttpGet]
        public IActionResult Index()
        {
            var employees = db.Employees.Include(e => e.Department).ToList();
            return View(employees);
        }
        /*------------------------------------------------------------------*/
        // View Details => View Details Of a Specific Employee
        [HttpGet]
        public IActionResult Details(int id)
        {
            var employee = db.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return RedirectToAction("Index");
            }
            return View(employee);
        }
        /*------------------------------------------------------------------*/
        // Create => Get Method To Show View That Contain Form
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.departments = new SelectList(db.Departments, "DeptId", "DeptName");
            return View();
        }
        /*------------------------------------------------------------------*/
        // Create - Post Method To Send Data To Server
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            db.Employees.Add(employee);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        /*------------------------------------------------------------------*/
        // Edit => Get Method To Show View That Contain Form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var empToUpdate = db.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
            if (empToUpdate == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag.departments = new SelectList(db.Departments, "DeptId", "DeptName");
            return View(empToUpdate);
        }
        /*------------------------------------------------------------------*/
        //// V01
        //// Edit - Post Method To Send Data To Server
        //[HttpPost]
        //public IActionResult Edit(Employee employee)
        //{
        //    db.Employees.Update(employee);
        //    db.SaveChanges();
        //    return RedirectToAction("Index");
        //}
        /*------------------------------------------------------------------*/
        // V02
        // Edit - Post Method To Send Data To Server
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            var empToUpdate = db.Employees.Find(employee.Id);
            if (empToUpdate == null)
            {
                return RedirectToAction("Index");
            }
            empToUpdate.Name = employee.Name;
            empToUpdate.Age = employee.Age;
            empToUpdate.Salary = employee.Salary;
            empToUpdate.DeptId = employee.DeptId;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        /*------------------------------------------------------------------*/
        // Two Steps
        // Modal
        public IActionResult Delete(int id)
        {
            var empToDelete = db.Employees.Find(id);
            if (empToDelete == null)
            {
                return RedirectToAction("Index");
            }
            db.Employees.Remove(empToDelete);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        /*------------------------------------------------------------------*/
    }
}
