using Employees;
using System;
using System.Collections.Generic;
using System.Globalization;
using Task4;


class Program
{
    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");
        //1 
        var firms = new List<Firm>
        {
            new Firm { Name = "Global Food Ltd", Founded = DateTime.Today.AddDays(-27), BusinessProfile = "Marketing", DirectorFullName = "Alice White", EmployeeCount = 80, Address = "London, UK" },
            new Firm { Name = "IT Step", Founded = DateTime.Today.AddYears(-26).AddDays(-10), BusinessProfile = "IT", DirectorFullName = "Dmitry Korchevsky", EmployeeCount = 90, Address = "Kyiv, Ukraine" },
            new Firm { Name = "Silicon Valley Innovations", Founded = DateTime.Today.AddYears(-7), BusinessProfile = "IT", DirectorFullName = "Emily Johnson", EmployeeCount = 200, Address = "San Jose, USA" },
            new Firm { Name = "Google", Founded = DateTime.Today.AddDays(-123), BusinessProfile = "IT", DirectorFullName = "Larry Page", EmployeeCount = 300, Address = "California, USA" },
            new Firm { Name = "White or Black?", Founded = DateTime.Today.AddYears(-77), BusinessProfile = "IT", DirectorFullName = "Brin Black", EmployeeCount = 115, Address = "Los Angeles, USA" }

        };
        FirmQueries.RunAllQueries(firms);

        //2
        List<Firm> firms2 = new List<Firm>
        {
            new Firm("White Food Co", new DateTime(2023, 4, 5), "Marketing", "John White", 150, "London, UK"),
            new Firm("Tech Innovations", new DateTime(2021, 1, 15), "IT", "Alice Brown", 99, "New York, USA"),
            new Firm("Black & White Ltd", new DateTime(2024, 4, 6), "Marketing", "Mike Black", 199, "London, UK"),
            new Firm("Healthy Food", new DateTime(2022, 12, 31), "Health", "Sarah White", 55, "London, UK"),
            new Firm("Fresh Start Ltd", DateTime.Today.AddDays(-123), "Retail", "Emma Green", 75, "Manchester, UK")
        };

        FirmQueries2.RunAllQueries(firms2);

        //3
        var firms3 = new List<Firm>
            {
                new Firm
                {
                    Name = "Global Food Ltd",
                    Founded = DateTime.Today.AddYears(-5),
                    BusinessProfile = "Food",
                    DirectorFullName = "Alice White",
                    EmployeeCount = 80,
                    Address = "London",
                    Employees = new List<Employee>
                    {
                        new Employee { FullName = "Nikola Tesla", Position = "Менеджер", Phone = "666777888", Email = "nik@gmail.com", Salary = 600 },
                        new Employee { FullName = "Napoleon Hill", Position = "Разработчик", Phone = "214523433", Email = "nap@gmail.com", Salary = 900 },
                        new Employee { FullName = "Diana Prince", Position = "Менеджер", Phone = "111393282", Email = "di.prince@gmail.com", Salary = 550 }
                    }
                },
                new Firm
                {
                    Name = "Tech Corp",
                    Founded = DateTime.Today.AddYears(-3),
                    BusinessProfile = "IT",
                    DirectorFullName = "Bob Johnson",
                    EmployeeCount = 150,
                    Address = "New York",
                    Employees = new List<Employee>
                    {
                        new Employee { FullName = "Steve Rogers", Position = "Менеджер", Phone = "231112233", Email = "SteveRogers@tech.com", Salary = 700 },
                        new Employee { FullName = "Bruce Wayne", Position = "Аналитик", Phone = "223344556", Email = "bruceWayne@tech.com", Salary = 800 },
                        new Employee { FullName = "Lionel Richie", Position = "Разработчик", Phone = "230987654", Email = "lionel_richie@tech.com", Salary = 750 }
                    }
                }
            };
        EmployeeQueries.RunEmployeeQueries(firms3);

        //4
        int[] numbers = { 121, 75, 81 };

        CustomSorter.PrintSortedDescending(numbers);
        CustomSorter.PrintSortedAscending(numbers); ;
    }
}
