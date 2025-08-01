using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharpQuestData.Data;
using SharpQuestModel.Models;

namespace SharpQuest.Controllers
{
    public class AddEmployeeController : Controller
    {
        ApplicationDBContext _dbContext;

        [BindProperty]
        public Employee Employee { get; set; }
        public AddEmployeeController(ApplicationDBContext db)
        {
            _dbContext = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AddEmployee(AddEmployeeModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            // 1. Create and save employee
            var employee = new Employee
            {
                Name = model.Name,
                SSN = model.SSN,
                DOB = model.DOB,
                Phone = model.Phone,
                Address = model.Address,
                City = model.City,
                State = model.State,
                Zip = model.Zip,
                JoinDate = model.JoinDate,
                ExitDate = model.ExitDate
            };

            _dbContext.Employees.Add(employee);
            _dbContext.SaveChanges();

            // 2. Create and save salary using the newly generated EmpId
            var salary = new EmployeeSalary
            {
                EmpId = employee.EmpId,
                FromDate = model.SalaryFromDate,
                ToDate = model.SalaryToDate,
                Title = model.Title,
                Salary = model.SalaryAmount
            };

            _dbContext.EmployeeSalary.Add(salary);
            _dbContext.SaveChanges();

            TempData["Success"] = "Employee added successfully!";
            return RedirectToAction("Index", "Employee");
        }
    }
}
