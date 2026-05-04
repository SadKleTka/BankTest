using Microsoft.EntityFrameworkCore;
using Practise.Data;
using Practise.Services;
using Practise.MiddleWare;
using Practise.Services.TransactionService;
using Practise.Services.WalletService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandler>();
app.MapControllers();
app.Run();