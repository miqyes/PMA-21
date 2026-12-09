using AccountApi.DTOs;
using AccountApi.Models;

namespace AccountApi.Mapping;

public static class AccountMapper
{
    public static XmlResponseDto Map(Account account)
    {
        return new XmlResponseDto
        {
            Id = account.Id,
            FullName = $"{account.Personal.Name} {account.Personal.Surname}",
            Birthday = account.Personal.Birthday.ToLocalTime().ToString("yyyy-MM-dd"),
            YearsOfExp = CalculateYears(account.Prof.Start)
        };
    }

    private static int CalculateYears(DateTime startDate)
    {
        int years = DateTime.Today.Year - startDate.Year;

        if (startDate.Date > DateTime.Today.AddYears(-years))
        {
            years--;
        }

        return years;
    }
}