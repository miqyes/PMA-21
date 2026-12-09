using Mapping;
using Microsoft.EntityFrameworkCore;
var Builder = WebApplication.CreateBuilder(args);

Builder.Services.AddControllers()
    .AddXmlSerializerFormatters();
Builder.Services.AddDbContext<AplicationDb>(options => options.UseSqlServer(Builder.Configuration.GetConnectionString("DefaultConnection")));

var App = Builder.Build();

App.UseHttpsRedirection();
App.UseAuthorization();
App.MapControllers();

App.Run();