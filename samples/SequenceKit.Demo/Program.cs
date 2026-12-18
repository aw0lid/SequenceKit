using System;
using SequenceKit;
using SequenceKit.Demo;

var employees = Repository.LoadEmployees();

var financeEmployees = employees
    .Where(employee => employee.DepartmentId == 1)
    .OrderBy(employee => employee.Salary)
    .ThenBy(employee => employee.LastName)
    .Take(5)
    .Select(employee => $"{employee.FullName}: {employee.Salary:C}");

foreach (var employee in financeEmployees)
    Console.WriteLine(employee);