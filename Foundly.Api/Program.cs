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

// Origins allowed to call the API from the browser (VS Code Live Server by default).
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins("http://localhost:5500", "http://127.0.0.1:5500")
    .WithHeaders("Content-Type")
    .WithMethods("GET", "POST")));

var app = builder.Build();

app.UseCors();

app.MapControllers();

app.Run();