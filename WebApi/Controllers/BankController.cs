using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankController : ControllerBase
    {
        private readonly BankService _bankService;

        // Para simplificar en este ejemplo inyectamos manualmente
        public BankController()
        {
            var account = new Account("001", 1000);
            var logger = new Application.Services.AuditLogger();
            _bankService = new BankService(account, logger);
        }

        [HttpPost("deposit")]
        public IActionResult Deposit([FromQuery] decimal amount)
        {
            _bankService.Deposit(amount);
            return Ok(new { message = $"Depósito de {amount} realizado.", balance = _bankService.GetBalance() });
        }

        [HttpPost("withdraw")]
        public IActionResult Withdraw([FromQuery] decimal amount)
        {
            try
            {
                _bankService.Withdraw(amount);
                return Ok(new { message = $"Retiro de {amount} realizado.", balance = _bankService.GetBalance() });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("balance")]
        public IActionResult GetBalance()
        {
            return Ok(new { balance = _bankService.GetBalance() });
        }
    }
}
