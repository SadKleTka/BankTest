using Microsoft.EntityFrameworkCore;
using Practise.Models;

namespace Practise.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    public DbSet<User> Users => Set<User>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Wallet>()
            .HasOne(w => w.User)
            .WithMany(u => u.Wallets)
            .HasForeignKey(w => w.UserId);
        
        modelBuilder.Entity<Transaction>()
            .HasOne(w => w.SenderWallet)
            .WithMany(w => w.SentTransactions)
            .HasForeignKey(w => w.SenderWalletId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Transaction>()
            .HasOne(w => w.ReceiverWallet)
            .WithMany(w => w.ReceivedTransactions)
            .HasForeignKey(w => w.ReceiverWalletId)
            .OnDelete(DeleteBehavior.Restrict);
            
        
    }
}