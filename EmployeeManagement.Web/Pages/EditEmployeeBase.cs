using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
  public class EditEmployeeBase : ComponentBase
  {
    [Inject]
    public IEmployeeService EmployeeService { get; set; }

    [Inject]
    public IDepartmentService DepartmentService { get; set; }

    [Inject]
    public NavigationManager NavigationManager { get; set; }

    public Employee Employee { get; set; } = new Employee();

    public List<Department> Departments { get; set; } = new List<Department>();

    public string DepartmentId { get; set; }

    public string PageHeader { get; set; }

    public string ErrorMessage { get; set; }

    [Parameter]
    public string Id { get; set; }

    protected async override Task OnInitializedAsync()
    {
      Departments = (await DepartmentService.GetDepartments()).ToList();

      if (!string.IsNullOrEmpty(Id))
      {
        // Modification
        PageHeader = "Edit Employee";
        Employee = await EmployeeService.GetEmployee(int.Parse(Id));
        DepartmentId = Employee.DepartmentId.ToString();
      }
      else
      {
        // Ajout
        PageHeader = "Add Employee";
        Employee = new Employee
        {
          DateOfBrith = DateTime.Today.AddYears(-25),
          Gender = Gender.Male
        };
        DepartmentId = Departments.FirstOrDefault()?.DepartmentId.ToString();
      }
    }

    protected async Task HandleValidSubmit()
    {
      Employee.DepartmentId = int.Parse(DepartmentId);
      Employee.Department = null;   // l'API n'a besoin que de DepartmentId

      try
      {
        if (Employee.EmployeeId == 0)
          await EmployeeService.CreateEmployee(Employee);    // POST
        else
          await EmployeeService.UpdateEmployee(Employee);    // PUT

        NavigationManager.NavigateTo("/EmployeeList");
      }
      catch (Exception ex)
      {
        ErrorMessage = ex.Message.Contains("Employee email already in use")
            ? "Cet email est déjà utilisé par un autre employé."
            : $"Enregistrement impossible : {ex.Message}";
      }
    }
  }
}