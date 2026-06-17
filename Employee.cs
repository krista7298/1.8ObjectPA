/*******************************************************************
* Name: Krista Agustin
* Date: 06/17/2026
* Assignment SDC220 Performance Assessment - Classes
*
* Employee class.
* This class represents an employee with a first name, last name,
* and monthly salary. The class includes a constructor and a method
* to update the monthly salary.
*/

public class Employee
{
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public double MonthlySalary { get; private set; }

    public Employee(string firstName, string lastName, double monthlySalary)
    {
        FirstName = firstName;
        LastName = lastName;

        if (monthlySalary >= 1000)
        {
            MonthlySalary = monthlySalary;
        }
    }

    public void UpdateMonthlySalary(double monthlySalary)
    {
        if (monthlySalary >= 1000)
        {
            MonthlySalary = monthlySalary;
        }
    }
}