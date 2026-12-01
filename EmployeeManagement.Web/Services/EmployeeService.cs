using EmployeeManagement.Models;
using System.Net.Http.Json;

namespace EmployeeManagement.Web.Services
{
  public class EmployeeService : IEmployeeService
  {
    private readonly HttpClient httpClient;

    public EmployeeService(HttpClient httpClient)
    {
      this.httpClient = httpClient;
    }

    public async Task<IEnumerable<Employee>> GetEmployees()
    {
      return await httpClient.GetFromJsonAsync<Employee[]>("api/employees");
    }

    public async Task<Employee> GetEmployee(int id)
    {
      return await httpClient.GetFromJsonAsync<Employee>($"api/employees/{id}");
    }

    public async Task<Employee> CreateEmployee(Employee newEmployee)
    {
      var response = await httpClient.PostAsJsonAsync("api/employees", newEmployee);
      await EnsureSuccess(response);
      return await response.Content.ReadFromJsonAsync<Employee>();
    }

    public async Task<Employee> UpdateEmployee(Employee updatedEmployee)
    {
      var response = await httpClient.PutAsJsonAsync($"api/employees/{updatedEmployee.EmployeeId}", updatedEmployee);
      await EnsureSuccess(response);
      return await response.Content.ReadFromJsonAsync<Employee>();
    }

    public async Task DeleteEmployee(int id)
    {
      var response = await httpClient.DeleteAsync($"api/employees/{id}");
      await EnsureSuccess(response);
    }

    // Si l'API renvoie une erreur (400, 404, 500), on remonte son message
    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
      if (!response.IsSuccessStatusCode)
      {
        var content = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException($"{(int)response.StatusCode} : {content}");
      }
    }
  }
}