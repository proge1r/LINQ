using System;
using System.Collections.Generic;
using System.Linq;

public static class FirmQueries2
{
    public static void RunAllQueries(List<Firm> firms)
    {
        Show("Все фирмы", firms);
        Show("Название содержит 'Food'", firms.Where(f => f.Name.Contains("Food", StringComparison.OrdinalIgnoreCase)));
        Show("Только маркетинг", firms.Where(f => f.BusinessProfile.Equals("Marketing", StringComparison.OrdinalIgnoreCase)));
        Show("Маркетинг или IT", firms.Where(f => f.BusinessProfile.Equals("Marketing", StringComparison.OrdinalIgnoreCase)
                                                || f.BusinessProfile.Equals("IT", StringComparison.OrdinalIgnoreCase)));
        Show("Сотрудников больше 100", firms.Where(f => f.EmployeeCount > 100));
        Show("Сотрудников от 100 до 300", firms.Where(f => f.EmployeeCount >= 100 && f.EmployeeCount <= 300));
        Show("Находятся в Лондоне", firms.Where(f => f.Address.Contains("London", StringComparison.OrdinalIgnoreCase)));
        Show("Фамилия директора White", firms.Where(f => GetLastName(f.DirectorFullName).Equals("White", StringComparison.OrdinalIgnoreCase)));
        Show("Основаны больше двух лет назад", firms.Where(f => (DateTime.Today - f.Founded).TotalDays > 730));
        Show("Основаны ровно 123 дня назад", firms.Where(f => (DateTime.Today - f.Founded).TotalDays == 123));
        Show("Фамилия директора Black и название содержит 'White'",
            firms.Where(f => GetLastName(f.DirectorFullName).Equals("Black", StringComparison.OrdinalIgnoreCase)
                          && f.Name.Contains("White", StringComparison.OrdinalIgnoreCase)));
    }

    private static void Show(string title, IEnumerable<Firm> selection)
    {
        Console.WriteLine($"\n+-+-+ {title} +-+-+");
        foreach (var firm in selection)
            Console.WriteLine(firm);
    }

    private static string GetLastName(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[^1] : "";
    }
}
