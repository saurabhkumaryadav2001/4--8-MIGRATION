using System.ComponentModel.DataAnnotations;
namespace EmployeeApi.Models;
public sealed class Employee
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(180)] public string Email { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Department { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
