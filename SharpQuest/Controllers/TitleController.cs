using Microsoft.AspNetCore.Mvc;
using SharpQuestData.Data;
using SharpQuestModel.ViewModel;

namespace SharpQuest.Controllers
{
    public class TitleController : Controller
    {
        ApplicationDBContext _dbContext;
        public TitleController(ApplicationDBContext db)
        {
            _dbContext = db;
        }

        public IActionResult Index()
        {
            List<TitleSalaryViewModel> result = _dbContext.EmployeeSalary
                .GroupBy(s => s.Title)
                .Select(g => new TitleSalaryViewModel
                {
                    Title = g.Key,
                    MinSalary = g.Min(s => s.Salary),
                    MaxSalary = g.Max(s => s.Salary)
                })
                .ToList();
            return View(result);
        }

        public IActionResult SearchTitle(string title)
        {
            List<TitleSalaryViewModel> result = _dbContext.EmployeeSalary
                 .GroupBy(s => s.Title)
                 .Select(g => new TitleSalaryViewModel
                 {
                     Title = g.Key,
                     MinSalary = g.Min(s => s.Salary),
                     MaxSalary = g.Max(s => s.Salary)
                 })
                 .ToList();

            if (!string.IsNullOrEmpty(title))
                result = result
                    .Where(vm => vm.Title != null && vm.Title.ToLower().Contains(title.ToLower()))
                    .ToList();

            return View("Index", result);
        }
    }
}
