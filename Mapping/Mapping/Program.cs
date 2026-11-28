using System.Xml.Serialization;
using Mapping;
using Mapping.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("Mongo"));
builder.Services.AddSingleton<AccountService>();

var app = builder.Build();

app.MapPost("/accounts", async (Account account, AccountService service) =>
{
    if (account.Id == Guid.Empty)
    {
        account.Id = Guid.NewGuid();
    }

    await service.SaveAsync(account);

    var xml = AccountMapper.ToXml(account);
    var serializer = new XmlSerializer(typeof(AccountXml));
    using var writer = new StringWriter();
    serializer.Serialize(writer, xml);
    return Results.Content(writer.ToString(), "application/xml");
});

app.MapGet("/accounts/{id:guid}", async (Guid id, AccountService service) =>
{
    var account = await service.GetByIdAsync(id);
    if (account is null)
    {
        return Results.NotFound(new { Message = "Person is not found" });
    }

    var xml = AccountMapper.ToXml(account);
    var serializer = new XmlSerializer(typeof(AccountXml));
    using var writer = new StringWriter();
    serializer.Serialize(writer, xml);
    return Results.Content(writer.ToString(), "application/xml");
});

app.MapGet("/accounts", async (AccountService service) =>
{
    var accounts = await service.GetAllAsync();
    var result = accounts.Select(AccountMapper.ToXml).ToList();

    var serializer = new XmlSerializer(typeof(List<AccountXml>));
    using var writer = new StringWriter();
    serializer.Serialize(writer, result);
    return Results.Content(writer.ToString(), "application/xml");
});

app.Run();