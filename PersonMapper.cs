using mapping.Dto;
using mapping.Models;

namespace mapping.Mapping;

public static class PersonMapper
{
    public static Person ToPerson(SubjectDto dto)
    {
        Person person = new Person();
        person.Id = dto.Id;
        person.FullName = dto.FirstName + " " + dto.SecondName;
        person.Age = dto.Age;
        person.BirthYear = dto.BirthDate;

        person.Address = dto.Address.Country + ", " + dto.Address.City + ", " + dto.Address.Street + " " + dto.Address.House + "" + dto.Address.PostalCode;

        person.Contacts = dto.Contact.Telephone + ", " + dto.Contact.Email + ", " + dto.Contact.Telegram;

        person.Work = dto.Work.Position + " at " + dto.Work.Company;
        person.Experience = dto.Work.Experience + " years";
        person.Salary = dto.Work.Salary + "$";

        return person;
    }
}