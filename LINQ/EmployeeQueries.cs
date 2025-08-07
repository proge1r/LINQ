using Employees;
using Employees;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Employees
{
    public static class EmployeeQueries
    {
        public static void RunEmployeeQueries(List<Firm> firms)
        {
            var specificFirmEmployees = firms
                .FirstOrDefault(f => f.Name == "Global Food Ltd")?
                .Employees ?? new List<Employee>();
            Console.WriteLine("--- Все сотрудники фирмы Global Food Ltd ---");
            ShowEmployees(specificFirmEmployees);

            var richEmployees = specificFirmEmployees.Where(e => e.Salary > 500);
            Console.WriteLine("--- Сотрудники Global Food Ltd с зарплатой > 500 ---");
            ShowEmployees(richEmployees);

            var managers = firms.SelectMany(f => f.Employees)
                .Where(e => e.Position.Equals("Менеджер", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine("--- Все менеджеры во всех фирмах ---");
            ShowEmployees(managers);


            var phone23 = firms.SelectMany(f => f.Employees)
                .Where(e => e.Phone.StartsWith("23"));
            Console.WriteLine("--- Сотрудники, у которых телефон начинается с '23' ---");
            ShowEmployees(phone23);

            var emailDi = firms.SelectMany(f => f.Employees)
                .Where(e => e.Email.StartsWith("di", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine("--- Сотрудники, у которых Email начинается с 'di' ---");
            ShowEmployees(emailDi);


            var lionelEmployees = firms.SelectMany(f => f.Employees)
                .Where(e => GetFirstName(e.FullName).Equals("Lionel", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine("--- Сотрудники с именем Lionel ---");
            ShowEmployees(lionelEmployees);
        }

        private static void ShowEmployees(IEnumerable<Employee> employees)
        {
            foreach (var e in employees)
            {
                Console.WriteLine(e);
                Console.WriteLine();
            }
        }

        private static string GetFirstName(string fullName)
        {
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0] : "";
        }
    }
}
