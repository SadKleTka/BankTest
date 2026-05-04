namespace Practise.Models;

public class User
{
    public User(string fullName, string email)
    {
        FullName = fullName;
        Email = email;
    }
    public long Id { get; set; } 
    public string FullName { get; set; }
    public string Email { get; set; }
    
    public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
}