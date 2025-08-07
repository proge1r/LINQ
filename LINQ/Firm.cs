using Employees;
using System;

public class Firm
{
    public string Name { get; set; }
    public DateTime Founded { get; set; }
    public string BusinessProfile { get; set; }
    public string DirectorFullName { get; set; }
    public int EmployeeCount { get; set; }
    public string Address { get; set; }

    public Firm() { }

    public override string ToString()
    {
        return $"""
        Название: {Name}
        Основана: {Founded.ToShortDateString()}
        Профиль: {BusinessProfile}
        Директор: {DirectorFullName}
        Сотрудников: {EmployeeCount}
        Адрес: {Address}
        """ + "\n";
    }

    //2
    public Firm(string name, DateTime founded, string business_profile, string directorFullName, int employee_count, string address)
    {
        Name = name;
        Founded = founded;
        BusinessProfile = business_profile;
        DirectorFullName = directorFullName;
        EmployeeCount = employee_count;
        Address = address;
    }

    //3
    public List<Employee> Employees { get; set; } = new List<Employee>();
}
