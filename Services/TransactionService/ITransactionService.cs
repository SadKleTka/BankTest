using Practise.Models.Dto;

namespace Practise.Services.TransactionService;

public interface ITransactionService
{
    public Task<TransactionToResponse> Transfer(TransferAmount ta, long userId);
}