namespace Inheritance.Models;

public class PartTimeEmployee:Employee
{
    public decimal HourRate { get; set; }
    public int CountOfHours { get; set; }
}