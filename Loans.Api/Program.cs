using Loans.Api.Clients;
using Loans.Api.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SmartSave.Shared;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<LoansDb>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Db")));
builder.Services.AddSmartSaveJwt(builder.Configuration);
builder.Services.AddHttpClient<TransactionsClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["TransactionsApi:BaseUrl"]!));
builder.Services.AddHttpClient<NotificationsClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["NotificationsApi:BaseUrl"]!);
    c.Timeout = TimeSpan.FromSeconds(2);
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<LoansDb>().Database.EnsureCreated();
app.MapOpenApi();
app.MapScalarApiReference();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
