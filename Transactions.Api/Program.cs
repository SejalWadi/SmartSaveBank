using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SmartSave.Shared;
using Transactions.Api.Clients;
using Transactions.Api.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<TransactionsDb>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Db")));
builder.Services.AddSmartSaveJwt(builder.Configuration);
builder.Services.AddHttpClient<AccountsClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["AccountsApi:BaseUrl"]!));
builder.Services.AddHttpClient<NotificationsClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["NotificationsApi:BaseUrl"]!);
    c.Timeout = TimeSpan.FromSeconds(2);
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<TransactionsDb>().Database.EnsureCreated();
app.MapOpenApi();
app.MapScalarApiReference();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
