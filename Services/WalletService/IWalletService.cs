using Practise.Models.Dto;
using Practise.Models;

namespace Practise.Services.WalletService;

public interface IWalletService
{
    public WalletToResponse CreateWallet(long userId);

    public WalletToResponse Deposit(long id, long userId, DepositAmount amount);
}