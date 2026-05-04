using Practise.Models;
using Practise.Models.Dto;

namespace Practise.Services;

public interface IUserService
{
    public UserToResponse CreateUser(User user);
    public List<WalletToResponse> GetAllWallets(long id);
}