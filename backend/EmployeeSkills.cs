using System.ComponentModel;
using Microsoft.SemanticKernel;

public class EmployeeSkills
{
    [KernelFunction]
    [Description("Gets the annual salary for a specific employee by their name.")]
    public static string GetSalary(
        [Description("The full name of the employee to look up.")]
        string employeeName)
    {
        // Simple mock data check. In a real app, this would query a database.
        return employeeName.ToLowerInvariant() switch
        {
            "alice" => "$120,000",
            "bob" => "$95,000",
            "charlie" => "$110,000",
            _ => "Salary information not found."
        };
    }
}