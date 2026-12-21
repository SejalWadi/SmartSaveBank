using Microsoft.EntityFrameworkCore;
using SavingsGoals.Api.Clients;
using SavingsGoals.Api.Data;
using Scalar.AspNetCore;
using SmartSave.Shared;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<GoalsDb>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Db")));
builder.Services.AddSmartSaveJwt(builder.Configuration);
builder.Services.AddHttpClient<TransactionsClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["TransactionsApi:BaseUrl"]!));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<GoalsDb>().Database.EnsureCreated();
app.MapOpenApi();
app.MapScalarApiReference();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
