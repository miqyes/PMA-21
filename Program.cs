
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddXmlSerializerFormatters();

WebApplication app = builder.Build();

app.MapControllers();

app.Run("http://*:8881");
