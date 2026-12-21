using Accounts.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Accounts.Api.Data;

public class AccountsDb(DbContextOptions<AccountsDb> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Account>().HasIndex(a => a.AccountNumber).IsUnique();
        b.Entity<Account>().HasIndex(a => a.UserId).IsUnique();
    }
}
