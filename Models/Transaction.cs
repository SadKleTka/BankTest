namespace Practise.Models;

public class Transaction
{

    public Transaction(DateTime createdAt, bool success, long senderWalletId, long receiverWalletId, int amount)
    {
        CreatedAt = createdAt;
        Success = success;
        SenderWalletId = senderWalletId;
        ReceiverWalletId = receiverWalletId;
        Amount = amount;
    }
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public bool Success { get; set; }
    public int Amount { get; set; }

    
    public long SenderWalletId { get; set; }
    public Wallet? SenderWallet { get; set; }
    public long ReceiverWalletId { get; set; }
    public Wallet? ReceiverWallet { get; set; }
}