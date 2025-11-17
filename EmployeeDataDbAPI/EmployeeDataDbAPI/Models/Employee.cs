using System.ComponentModel.DataAnnotations;

namespace EmployeeDataDbAPI.Models
{
    public class Employee
    {
        
            public int Id { get; set; }
        [Required]
        [StringLength(10)]
        public string? EmployeeId{ get; set; }
        [Required]
        [StringLength(50)]
        public string? Name { get; set; }
        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }
        
    }
}
