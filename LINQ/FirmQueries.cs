using System;
using System.Collections.Generic;
using System.Linq;

public static class FirmQueries
{
    public static void RunAllQueries(List<Firm> firms)
    {
        Show("Все фирмы", firms);
        Show("Название содержит 'Food'", NameContainsFood(firms));
        Show("Только маркетинг", InMarketing(firms));
        Show("Маркетинг или IT", InMarketingOrIT(firms));
        Show("Сотрудников больше 100", EmployeeCountGreaterThan100(firms));
        Show("Сотрудников от 100 до 300", EmployeeCountBetween100And300(firms));
        Show("Находятся в Лондоне", LocatedInLondon(firms));
        Show("Фамилия директора White", DirectorLastNameIsWhite(firms));
        Show("Основаны больше двух лет назад", FoundedMoreThanTwoYearsAgo(firms));
        Show("Основаны ровно 123 дня назад", Founded123DaysAgo(firms));
        Show("Фамилия директора Black и название содержит 'White'", DirectorLastNameBlackAndNameContainsWhite(firms));
    }

    private static void Show(string title, IEnumerable<Firm> selection)
    {
        Console.WriteLine($"\n----- {title} -----");
        foreach (var firm in selection)
            Console.WriteLine(firm);
    }

    private static IEnumerable<Firm> NameContainsFood(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm firm in firms)
        {
            if (firm.Name.ToLower().Contains("food"))
            {
                result.Add(firm);
            }
        }
        return result;
    }

    private static IEnumerable<Firm> InMarketing(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm f in firms)
        {
            if (f.BusinessProfile.ToLower() == "marketing")
                result.Add(f);
        }
        return result;
    }
    private static IEnumerable<Firm> InMarketingOrIT(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm f in firms)
        {
            string profile = f.BusinessProfile.ToLower();
            if (profile == "marketing" || profile == "it")
                result.Add(f);
        }
        return result;
    }
    private static IEnumerable<Firm> EmployeeCountGreaterThan100(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm f in firms)
        {
            if (f.EmployeeCount > 100)
                result.Add(f);
        }
        return result;
    }

    private static IEnumerable<Firm> EmployeeCountBetween100And300(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm f in firms)
        {
            if (f.EmployeeCount >= 100 && f.EmployeeCount <= 300)
                result.Add(f);
        }
        return result;
    }
    private static IEnumerable<Firm> LocatedInLondon(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm f in firms)
        {
            if (f.Address.ToLower().Contains("london"))
                result.Add(f);
        }
        return result;
    }
    private static IEnumerable<Firm> DirectorLastNameIsWhite(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm f in firms)
        {
            string[] parts = f.DirectorFullName.Split(' ');
            string lastName = parts[parts.Length - 1].ToLower();
            if (lastName == "white")
                result.Add(f);
        }
        return result;
    }


    private static IEnumerable<Firm> FoundedMoreThanTwoYearsAgo(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm f in firms)
        {
            double days = (DateTime.Today - f.Founded).TotalDays;
            if (days > 730)
                result.Add(f);
        }
        return result;
    }
    private static IEnumerable<Firm> Founded123DaysAgo(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm f in firms)
        {
            double days = (DateTime.Today - f.Founded).TotalDays;
            if ((int)days == 123)
                result.Add(f);
        }
        return result;
    }
    private static IEnumerable<Firm> DirectorLastNameBlackAndNameContainsWhite(IEnumerable<Firm> firms)
    {
        List<Firm> result = new List<Firm>();
        foreach (Firm f in firms)
        {
            string[] parts = f.DirectorFullName.Split(' ');
            string lastName = parts[parts.Length - 1].ToLower();
            bool nameHasWhite = f.Name.ToLower().Contains("white");
            if (lastName == "black" && nameHasWhite)
                result.Add(f);
        }
        return result;
    }

}
