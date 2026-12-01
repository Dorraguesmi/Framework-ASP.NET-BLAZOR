using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
  public class Employee
  {
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Le prénom est obligatoire")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Le prénom doit contenir au moins 2 caractères")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "Email invalide")]
    public string Email { get; set; }

    public DateTime DateOfBrith { get; set; }
    public Gender Gender { get; set; }
    public int DepartmentId { get; set; }
    public Department Department { get; set; }
    public string PhotoPath { get; set; }
  }

  public enum Gender
  {
    Male,
    Female,
    Other
  }
}