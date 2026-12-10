using Foundly.Api.Data;
using Foundly.Api.Entities;
using Foundly.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FoundlyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FoundlyDB")));

builder.Services.AddControllers();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

app.MapControllers();

app.Run();
