// See https://aka.ms/new-console-template for more information
/*******************************************************************
* Name: Krista Agustin
* Date: 06/17/2026
* Assignment SDC220 Performance Assessment - Classes
*
* Main application class.
* This application creates Employee objects, displays their initial
* information, updates their names and salaries, and displays the
* updated employee information.
*/

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\nKrista Agustin - Week 1 PA Classes\n");

        Employee employee1 = new Employee("John", "Jones", 0.00);
        Employee employee2 = new Employee("Jane", "Jamison", 2500.00);

        Console.WriteLine("Initial information for each employee");

        Console.WriteLine("Name: {0} {1}", employee1.FirstName, employee1.LastName);
        Console.WriteLine("Monthly Salary: ${0:F2}\n", employee1.MonthlySalary);

        Console.WriteLine("Name: {0} {1}", employee2.FirstName, employee2.LastName);
        Console.WriteLine("Monthly Salary: ${0:F2}\n", employee2.MonthlySalary);

        employee1.LastName = "Smith";
        employee2.FirstName = "Janey";

        employee1.UpdateMonthlySalary(1500.00);
        employee2.UpdateMonthlySalary(2750.00);

        Console.WriteLine("Updated information for each employee");

        Console.WriteLine("Name: {0} {1}", employee1.FirstName, employee1.LastName);
        Console.WriteLine("Monthly Salary: ${0:F2}\n", employee1.MonthlySalary);

        Console.WriteLine("Name: {0} {1}", employee2.FirstName, employee2.LastName);
        Console.WriteLine("Monthly Salary: ${0:F2}", employee2.MonthlySalary);
    }
}
