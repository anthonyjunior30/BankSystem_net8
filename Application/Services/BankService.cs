using Domain.Entities;

namespace Application.Services
{
    public class BankService
    {
        private readonly Account _account;
        private readonly AuditLogger _logger;
        private Account account;
        private AuditLogger logger; // Remove global:: prefix

        public BankService(Account account, AuditLogger logger) // Remove global:: prefix
        {
            _account = account;
            _logger = logger;

            // Suscriptores con expresiones lambda
            _account.OnTransaction += (sender, e) =>
            {
                _logger.Log($"[{e.Type}] Monto: {e.Amount}, Nuevo saldo: {e.NewBalance}");
            };

            _account.OnTransaction += (sender, e) =>
            {
                if (e.Type == "Retiro" && e.Amount > 5000)
                    _logger.Log("⚠️ Alerta: Retiro excede el límite de seguridad.");
            };
        }

        public void Deposit(decimal amount) => _account.Deposit(amount);
        public void Withdraw(decimal amount) => _account.Withdraw(amount);
        public decimal GetBalance() => _account.Balance;
    }
}
