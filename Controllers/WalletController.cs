using Microsoft.AspNetCore.Mvc;
using Practise.Models;
using Practise.Models.Dto;
using Practise.Services.WalletService;

namespace Practise.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WalletController : ControllerBase
{
    private readonly ILogger<WalletController> _logger;
    private readonly IWalletService _walletService;

    public WalletController(ILogger<WalletController> logger, IWalletService walletService)
    {
        _logger = logger;
        _walletService = walletService;
    }

    [HttpPost]
    public ActionResult<WalletToResponse> CreateWallet
    (
        [FromHeader(Name = "UserId")] long userId
    )
    {
        _logger.LogInformation("CreateWallet has been called.");
        return Ok(_walletService.CreateWallet(userId));
    }

    [HttpPut("{id}/deposit")]
    public ActionResult<WalletToResponse> Deposit
    (
        [FromRoute] long id,
        [FromHeader(Name = "UserId")] long userId,
        [FromBody] DepositAmount amount
    )
    {
        _logger.LogInformation("Deposit has been called.");
        return Ok(_walletService.Deposit(id, userId, amount));
    }

}