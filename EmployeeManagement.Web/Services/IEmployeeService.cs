using EmployeeManagement.Models;

namespace EmployeeManagement.Web.Services
{
  public interface IEmployeeService
  {
    Task<IEnumerable<Employee>> GetEmployees();
    Task<Employee> GetEmployee(int id);
    Task<Employee> CreateEmployee(Employee newEmployee);
    Task<Employee> UpdateEmployee(Employee updatedEmployee);
    Task DeleteEmployee(int id);
  }
}