using Microsoft.AspNetCore.Mvc;
using Practise.Data;
using Practise.Models;
using Practise.Models.Dto;

namespace Practise.Services.WalletService;

public class WalletService : IWalletService
{
    private readonly ApplicationDbContext _dbContext;
    
    public WalletService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public WalletToResponse CreateWallet(long userId)
    {
        if (_dbContext.Users.Any(x => x.Id != userId))
            throw new KeyNotFoundException("User not found");
        var user =  _dbContext.Users.FirstOrDefault(x => x.Id == userId);
        
        var wallet = new Wallet(userId);
        wallet.User = user;
        
        _dbContext.Wallets.Add(wallet);
        _dbContext.SaveChanges();
        
        return ToResponse(wallet);
    }

    public WalletToResponse Deposit(long id, long userId, DepositAmount amount)
    {
        var wallet = _dbContext.Wallets.FirstOrDefault(x => x.Id == id);
        if (wallet is null)
            throw new KeyNotFoundException("Wallet not found");
        
        var user = _dbContext.Users.FirstOrDefault(x => x.Id == userId);
        if (user is null)
            throw new KeyNotFoundException("User not found");
        
        if (wallet.User.Id != user.Id)
            throw new ArgumentException("You cannot deposit a different user");
        
        wallet.Balance += amount.Amount;
        _dbContext.Wallets.Update(wallet);
        _dbContext.SaveChanges();
        
        return ToResponse(wallet);
    }
    
    

    private WalletToResponse ToResponse(Wallet wallet)
    {
        return new WalletToResponse(wallet.User.FullName, wallet.Balance, wallet.Currency);
    }
}