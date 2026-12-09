using System;
using System.ComponentModel.DataAnnotations;
namespace EmployeeApi.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string Name { get; set; }
        [Required, EmailAddress, StringLength(180)] public string Email { get; set; }
        [Required, StringLength(80)] public string Department { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
