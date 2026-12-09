using AccountApi.DTOs;
using AccountApi.Mapping;
using AccountApi.Models;
using AccountApi.Services;
using AccountApi.Settings;
using System.Xml.Serialization;


var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDbSettings"));

builder.Services.AddSingleton<AccountService>();

var app = builder.Build();

app.MapPost("/account", async (CreateAccountDto dto, AccountService service) =>
{
    var account = new Account
    {
        Id = Guid.NewGuid(),
        Personal = new Personal
        {
            Name = dto.Name,
            Surname = dto.Surname,
            Birthday = dto.Birthday
        },
        Prof = new Prof
        {
            Start = dto.Start
        }
    };

    var created = await service.CreateAsync(account);
    var response = AccountMapper.Map(created);
    var serializer = new XmlSerializer(typeof(XmlResponseDto));
    using var writer = new StringWriter();
    serializer.Serialize(writer, response);
    return Results.Content(writer.ToString(), "application/xml");
});
app.MapGet("/account", async (AccountService service) =>
{
    var accounts = await service.GetAllAsync();
    var response = accounts.Select(AccountMapper.Map).ToList();
    var serializer = new XmlSerializer(typeof(List<XmlResponseDto>));
    using var writer = new StringWriter();
    serializer.Serialize(writer, response);
    return Results.Content(writer.ToString(), "application/xml");
});
app.Run();
