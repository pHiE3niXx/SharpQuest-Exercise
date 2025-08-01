using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharpQuestData.Data;
using SharpQuestModel.Models;
using SharpQuestModel.ViewModel;

namespace SharpQuest.Controllers
{
    public class EmployeeController : Controller
    {
        ApplicationDBContext _dbContext;
        public EmployeeController(ApplicationDBContext db)
        {
            _dbContext = db;
        }
        public IActionResult Index()
        {
            List<EmployeeSalaryViewModel> result = _dbContext.Employees
                    .Select(emp => new EmployeeSalaryViewModel
                    {
                        Employee = emp,
                        SalaryRecord = _dbContext.EmployeeSalary
                            .Where(s => s.EmpId == emp.EmpId)
                            .OrderByDescending(s => s.Salary)
                            .FirstOrDefault()
                    })
                    .Where(e => e.SalaryRecord != null)
                    .ToList();

           
            return View(result);
        }

        public IActionResult SearchEmployee(string name, string title, decimal? minSalary)
        {
            var query = _dbContext.Employees
                .Select(e => new EmployeeSalaryViewModel
                {
                    Employee = e,
                    SalaryRecord = _dbContext.EmployeeSalary
                        .Where(s => s.EmpId == e.EmpId)
                        .OrderByDescending(s => s.Salary)
                        .FirstOrDefault()
                })
                .Where(vm => vm.SalaryRecord != null);

            if (!string.IsNullOrEmpty(name))
                query = query.Where(vm => vm.Employee.Name.ToLower().Contains(name.ToLower()));

            if (!string.IsNullOrEmpty(title))
                query = query.Where(vm => vm.SalaryRecord.Title.ToLower().Contains(title.ToLower()));

            if (minSalary.HasValue)
                query = query.Where(vm => vm.SalaryRecord.Salary >= minSalary.Value);

            return View("Index", query.ToList());
        }
    }
}
