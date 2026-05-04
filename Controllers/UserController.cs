using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Practise.Services;
using Practise.Models;
using Practise.Models.Dto;

namespace Practise.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly ILogger<UserController> _logger;
    private readonly IUserService _service;

    public UserController(IUserService service, ILogger<UserController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    public ActionResult<UserToResponse> CreateUser(
        [FromBody] User user
        )
    {
        _logger.LogInformation("User Creating Service Started...");
        return Ok(_service.CreateUser(user));
    }

    [HttpGet("{id}/wallets")]
    public ActionResult<List<WalletToResponse>> GetAllWallets
    (
        [FromRoute] long id
    )
    {
        _logger.LogInformation("User getting wallets");
        return Ok(_service.GetAllWallets(id));
    }
    
   
    
}