using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EmployeeManagement.Web.Pages
{
  public class EmployeeListBase : ComponentBase
  {
    [Inject]
    public IEmployeeService EmployeeService { get; set; }

    [Inject]
    public IJSRuntime JS { get; set; }

    public IEnumerable<Employee> Employees { get; set; }

    public string ErrorMessage { get; set; }

    protected override async Task OnInitializedAsync()
    {
      Employees = new List<Employee>();
      Employees = (await EmployeeService.GetEmployees()).ToList();
    }

    protected async Task DeleteEmployee(Employee employee)
    {
      bool confirmed = await JS.InvokeAsync<bool>("confirm",
          $"Supprimer {employee.FirstName} {employee.LastName} ?");

      if (!confirmed)
        return;

      try
      {
        await EmployeeService.DeleteEmployee(employee.EmployeeId);
        Employees = (await EmployeeService.GetEmployees()).ToList();   // rafraîchir la liste
        ErrorMessage = null;
      }
      catch (Exception ex)
      {
        ErrorMessage = $"Suppression impossible : {ex.Message}";
      }
    }
  }
}