using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EmployeeManagement.Web.Pages
{
  public class EmployeeDetailsBase : ComponentBase
  {
    public Employee Employee { get; set; } = new Employee();

    [Inject]
    public IEmployeeService EmployeeService { get; set; }

    [Inject]
    public NavigationManager NavigationManager { get; set; }

    [Inject]
    public IJSRuntime JS { get; set; }

    [Parameter]
    public string Id { get; set; }

    public string ErrorMessage { get; set; }

    protected async override Task OnInitializedAsync()
    {
      Id = Id ?? "1";
      Employee = await EmployeeService.GetEmployee(int.Parse(Id));
    }

    protected async Task DeleteEmployee()
    {
      bool confirmed = await JS.InvokeAsync<bool>("confirm",
          $"Supprimer {Employee.FirstName} {Employee.LastName} ?");

      if (!confirmed)
        return;

      try
      {
        await EmployeeService.DeleteEmployee(Employee.EmployeeId);
        NavigationManager.NavigateTo("/EmployeeList");
      }
      catch (Exception ex)
      {
        ErrorMessage = $"Suppression impossible : {ex.Message}";
      }
    }
  }
}