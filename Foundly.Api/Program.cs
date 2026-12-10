using Foundly.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FoundlyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FoundlyDB")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FoundlyDbContext>();
    Console.WriteLine($"Roles: {db.Roles.Count()}");
}
app.Run();
