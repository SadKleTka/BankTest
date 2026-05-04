using Practise.Data;
using Practise.Models;
using Practise.Models.Dto;

namespace Practise.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }
    public UserToResponse CreateUser(User user)
    {
        if (!user.Email.EndsWith("@gmail.com"))
            throw new ArgumentException("Not a valid email");
        
        if (_context.Users.Any(x => x.Email == user.Email))
            throw new BadHttpRequestException("Email is already taken");
        
        if (string.IsNullOrEmpty(user.FullName))
            throw new ArgumentException("Not a valid name");
        _context.Users.Add(user);
        _context.SaveChanges();
        return ToResponse(user);

    }

    public List<WalletToResponse> GetAllWallets(long id)
    {
        var user = _context.Users.FirstOrDefault(x => x.Id == id);
        if (user is null)
            throw new ArgumentException("User not found");

        var wallets = _context.Wallets.OrderByDescending(x => x.UserId == id).ToList();
        if (wallets.Capacity == 0)
            throw new ArgumentException("No wallets found");
        
        return ToResponseWallets(wallets);
    }

    private List<WalletToResponse> ToResponseWallets(List<Wallet> wallet)
    {
        List<WalletToResponse> wallets = new List<WalletToResponse>();
        foreach (var walletItem in wallet)
        {
            wallets.Add(new WalletToResponse(walletItem.User.FullName, walletItem.Balance, walletItem.Currency));
        }

        return wallets;
    }

    private UserToResponse ToResponse(User user)
    {
        return new UserToResponse(user.FullName, user.Email);
    }

}