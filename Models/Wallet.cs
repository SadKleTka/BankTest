namespace Practise.Models;

public class Wallet
{

    public Wallet(long userId)
    {
        UserId = userId;
    }
    
    public long Id { get; set; }
    public int Balance { get; set; } = 0;
    public string Currency { get; set; } = "USD";
    
    public long UserId { get; set; }
    public User User { get; set; }
    
    public ICollection<Transaction> SentTransactions { get; set; } = new List<Transaction>();
    public ICollection<Transaction> ReceivedTransactions { get; set; } = new List<Transaction>();
}