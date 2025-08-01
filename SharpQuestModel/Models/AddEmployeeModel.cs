using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpQuestModel.Models
{
    public class AddEmployeeModel : IValidatableObject
    {
        public int EmpId { get; set; }
        public string Name { get; set; }

        public string SSN { get; set; }

        public DateTime DOB { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string Phone { get; set; }
        public DateTime JoinDate { get; set; }
        public DateTime? ExitDate { get; set; }

        public DateTime SalaryFromDate { get; set; }

        public DateTime? SalaryToDate { get; set; }

        public string Title { get; set; }
        public decimal SalaryAmount { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Validation 1: Join Date must be ≤ Exit Date
            if (ExitDate.HasValue && JoinDate > ExitDate.Value)
            {
                yield return new ValidationResult("Join Date cannot be after Exit Date.", new[] { nameof(JoinDate), nameof(ExitDate) });
            }

            // Validation 2: Salary From Date must be ≤ To Date
            if (SalaryToDate.HasValue && SalaryFromDate > SalaryToDate.Value)
            {
                yield return new ValidationResult("Salary From Date cannot be after To Date.", new[] { nameof(SalaryFromDate), nameof(SalaryToDate) });
            }
        }
    }
}
