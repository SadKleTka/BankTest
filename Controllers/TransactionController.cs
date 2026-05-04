using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Practise.Models.Dto;
using Practise.Services.TransactionService;

namespace Practise.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionController : ControllerBase
{
    private readonly ILogger<TransactionController> _logger;
    private readonly ITransactionService _transactionService;
    public TransactionController(ILogger<TransactionController> logger, ITransactionService transactionService)
    {
        _logger = logger;
        _transactionService = transactionService;
    }
    
    [HttpPost("transfer")]
    public async Task<ActionResult<TransactionToResponse>> Transfer
    (
        [FromBody] TransferAmount ta,
        [FromHeader(Name = "UserId")] long userId
    )
    {
        _logger.LogInformation("Received transfer request");
        return Ok(await _transactionService.Transfer(ta, userId));
    }
    
}