using System.Globalization;

namespace Mapping;

public static class AccountMapper
{
    public static AccountXml ToXml(Account account)
    {
        return new AccountXml
        {
            Id = account.Id,
            FullName = $"{account.Personal.Name} {account.Personal.Surname}".Trim(),
            Birthday = account.Personal.Birthday.ToString("yyyy-MM-dd"),
            YearsOfExp = CalculateYears(account.Prof.Start)
        };
    }

    private static int CalculateYears(DateTime start)
    {
        var today = DateTime.Today;
        var startDate = start.Date;

        var years = today.Year - startDate.Year;
        if (startDate > today.AddYears(-years))
        {
            years--;
        }
        return Math.Max(years, 0);
    }
}