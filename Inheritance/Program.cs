using Inheritance.Context;
using Inheritance.Models;

namespace Inheritance;

class Program
{
    static void Main(string[] args)
    {
        #region TPCT

        using MyCompanyDbContext dbContext = new MyCompanyDbContext();

        // FullTimeEmployee fullTime = new FullTimeEmployee()
        // {
        //     Name = "Omar",
        //     Address = "Cairo",
        //     Salary = 50000,
        //     Age = 20,
        //     StartDate = DateTime.Now
        // };
        // dbContext.FullTimeEmployees.Add(fullTime);
        //
        // PartTimeEmployee partTime = new PartTimeEmployee()
        // {
        //     Name = "Mona",
        //     Address = "Giza",
        //     CountOfHours = 100,
        //     Age = 30,
        //     HourRate= 300,
        // };
        //
        // dbContext.PartTimeEmployees.Add(partTime);
        //
        // dbContext.SaveChanges();

        // var FullTime = dbContext.FullTimeEmployees.FirstOrDefault(f => f.Id == 1);
        //
        // if (FullTime is not null)
        // {
        //     Console.WriteLine(FullTime.Id);
        //     Console.WriteLine(FullTime.Name);
        // }
        //
        // var PartTime = dbContext.PartTimeEmployees.FirstOrDefault(f => f.Id == 1);
        //
        // if (PartTime is not null)
        // {
        //     Console.WriteLine(PartTime.Id);
        //     Console.WriteLine(PartTime.Name);
        // }
        
        #endregion

        #region TPH

        // FullTimeEmployee fullTime = new FullTimeEmployee()
        // {
        //     Name = "Omar",
        //     Address = "Cairo",
        //     Salary = 50000,
        //     Age = 20,
        //     StartDate = DateTime.Now
        // };
        //
        // PartTimeEmployee partTime = new PartTimeEmployee()
        // {
        //     Name = "Mona",
        //     Address = "Giza",
        //     CountOfHours = 100,
        //     Age = 30,
        //     HourRate= 300,
        // };
        //
        // dbContext.Employees.Add(fullTime);
        // dbContext.Employees.Add(partTime);
        //
        // Employee employee = new Employee()
        // {
        //     Name = "faisal",
        //     Age = 21,
        //     Address = "cairo"
        // };
        //
        // dbContext.Employees.Add(employee);
        // dbContext.SaveChanges();


        // var employess = dbContext.Employees.ToList();
        //
        // foreach (var employee in employess)
        // {
        //     Console.WriteLine(employee.Id);
        //     Console.WriteLine(employee.Name);
        //     Console.WriteLine(employee.Age);
        // }

        // var full = dbContext.Set<FullTimeEmployee>().FirstOrDefault();
        //
        // if (full is not null)
        // {
        //     Console.WriteLine(full.Id);
        //     Console.WriteLine(full.Name);
        //     Console.WriteLine(full.Age);
        //     Console.WriteLine(full.Salary);
        // }

        
        // var Part = dbContext.Set<PartTimeEmployee>().FirstOrDefault();
        //
        // if (Part is not null)
        // {
        //     Console.WriteLine(Part.Id);
        //     Console.WriteLine(Part.Name);
        //     Console.WriteLine(Part.Age);
        //     Console.WriteLine(Part.CountOfHours);
        // }

        // var employee = dbContext.Employees;
        //
        // if (employee is not null)
        // {
        //     foreach (var emp in employee.OfType<FullTimeEmployee>())
        //     {
        //         Console.WriteLine(emp.Id);
        //         Console.WriteLine(emp.Name);
        //         Console.WriteLine(emp.Age);
        //         Console.WriteLine(emp.Salary);
        //     }
        // }


        #endregion
        
        
        // FullTimeEmployee fullTime = new FullTimeEmployee()
        // {
        //     Name = "Omar",
        //     Address = "Cairo",
        //     Salary = 50000,
        //     Age = 20,
        //     StartDate = DateTime.Now
        // };
        //
        // dbContext.FullTimeEmployees.Add(fullTime);
        // PartTimeEmployee partTime = new PartTimeEmployee()
        // {
        //     Name = "Mona",
        //     Address = "Giza",
        //     CountOfHours = 100,
        //     Age = 30,
        //     HourRate= 300,
        // };
        //
        // dbContext.PartTimeEmployees.Add(partTime);
        
        // Employee employee = new Employee()
        // {
        //     Name = "faisal",
        //     Age = 21,
        //     Address = "cairo"
        // };
        //
        // dbContext.Employees.Add(employee);
        // dbContext.SaveChanges();


        var employee = dbContext.Employees;
        if (employee is not null)
        {
            foreach (var employee1 in employee.OfType<PartTimeEmployee>())
            {
                Console.WriteLine(employee1.Id);
                Console.WriteLine(employee1.HourRate);
            }
        }


    }
}