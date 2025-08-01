using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpQuestModel.Models
{
    public class EmployeeSalary
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } // Primary key for EmployeeSalary

        [Required]
        public DateTime FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public decimal Salary { get; set; }

        // Foreign Key
        [Required]
        public int EmpId { get; set; }

        // Navigation Property
        [ForeignKey("EmpId")]
        public Employee Employee { get; set; }
    }
}
