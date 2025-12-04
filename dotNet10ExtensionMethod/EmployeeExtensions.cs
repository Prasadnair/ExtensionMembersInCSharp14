using System;
using System.Collections.Generic;
using System.Text;

namespace dotNet10ExtensionMethod
{
    public static class EmployeeExtensions
    {
        extension(Employee emp)
        {
            public string FullName => $"{emp.FirstName} {emp.LastName}";

            public int Age => DateTime.Now.Year - emp.DateofBirth.Year;

            public bool IsAdult => emp.Age >= 18;


        }
        extension(Employee)
        {
            public static Employee Create(string firstName, string lastName, DateOnly dateOfBirth)
            {
                return new Employee
                {
                    FirstName = firstName,
                    LastName = lastName,
                    DateofBirth = dateOfBirth
                };
            }

        }
    }
}
