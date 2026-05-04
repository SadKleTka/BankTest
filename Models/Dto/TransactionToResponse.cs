namespace Practise.Models.Dto;

public record TransactionToResponse(DateTime CreatedAt, bool Success, long SenderWalletId, long ReceiverWalletId, int Amount);