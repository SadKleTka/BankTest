using Practise.Data;
using Practise.Models.Dto;
using Practise.Models;

namespace Practise.Services.TransactionService;

public class TransactionService : ITransactionService
{
    private readonly ApplicationDbContext _dbContext;
    
    public  TransactionService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public TransactionToResponse Transfer(TransferAmount ta, long userId)
    {
        var userWhoSent = _dbContext.Users.FirstOrDefault(x => x.Id == userId);
        if (userWhoSent is null)
            throw new KeyNotFoundException("User not found");

        var senderWallet = _dbContext.Wallets.FirstOrDefault(x => x.Id == ta.SentWalletId);
        if (senderWallet is null)
            throw new KeyNotFoundException("Sender Wallet not found");

        var receiverWallet = _dbContext.Wallets.FirstOrDefault(x => x.Id == ta.ReceiverWalletId);
        if (receiverWallet is null)
            throw new KeyNotFoundException("Receiver Wallet not found");

        if (senderWallet.User.Id != userWhoSent.Id)
            throw new ArgumentException("You can`t sent from not your wallet");
        if (ta.Amount > senderWallet.Balance)
            throw new ArgumentException("You have no money on the balance");
        
        senderWallet.Balance -= ta.Amount;
        receiverWallet.Balance += ta.Amount;
        _dbContext.Wallets.Update(senderWallet);
        _dbContext.Wallets.Update(receiverWallet);
        var transaction = new Transaction(DateTime.UtcNow, true, senderWallet.Id, receiverWallet.Id, ta.Amount);
        _dbContext.Transactions.Add(transaction);
        _dbContext.SaveChanges();
        return ToResponse(transaction);
    }

    private TransactionToResponse ToResponse(Transaction transaction)
    {
        return new TransactionToResponse(DateTime.Now, transaction.Success, transaction.SenderWalletId, transaction.ReceiverWalletId, transaction.Amount);
    }
}