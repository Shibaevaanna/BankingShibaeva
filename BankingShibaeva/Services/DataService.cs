using BankingShibaeva.Models;
using BankingShibaeva.Extensions;

namespace BankingShibaeva.Services
{
    public class DataService : IDataService
    {
        private readonly List<Client> _clients;
        private readonly List<Account> _accounts;
        private readonly List<Card> _cards;
        private readonly List<Loan> _loans;
        private readonly List<Deposit> _deposits;
        private readonly List<Transaction> _transactions;
        private readonly List<FinancialAnalytic> _analytics;
        private readonly List<ExpenseCategory> _categories;

        public DataService()
        {
            _clients = new();
            _accounts = new();
            _cards = new();
            _loans = new();
            _deposits = new();
            _transactions = new();
            _analytics = new();
            _categories = new();

            InitializeTestData();
        }

        private void InitializeTestData()
        {
            // Тестовые данные
            _clients.Add(new Client
            {
                ClientId = 1,
                FirstName = "Анна",
                LastName = "Шибаева",
                Patronymic = "Сергеевна",
                PhoneNumber = "+79991234567",
                Email = "anna@bank.ru",
                RegistrationDate = DateTime.Now.AddYears(-1),
                ClientStatus = "Active"
            });

            _clients.Add(new Client
            {
                ClientId = 2,
                FirstName = "Иван",
                LastName = "Петров",
                Patronymic = "Иванович",
                PhoneNumber = "+79997654321",
                Email = "ivan@bank.ru",
                RegistrationDate = DateTime.Now.AddYears(-2),
                ClientStatus = "Active"
            });

            _accounts.Add(new Account
            {
                AccountId = 1,
                ClientId = 1,
                AccountNumber = "40817810000000000001",
                AccountType = "Расчетный",
                Currency = "RUB",
                Balance = 150000.50m,
                OpeningDate = DateTime.Now.AddYears(-1),
                AccountStatus = "Active"
            });

            _accounts.Add(new Account
            {
                AccountId = 2,
                ClientId = 1,
                AccountNumber = "40817810000000000002",
                AccountType = "Сберегательный",
                Currency = "RUB",
                Balance = 50000.00m,
                OpeningDate = DateTime.Now.AddMonths(-6),
                AccountStatus = "Active"
            });

            // Добавьте остальные тестовые данные аналогично...
        }

        // Остальные методы остаются без изменений
        public List<Account> GetUserAccounts(int clientId) =>
            _accounts.Where(a => a.ClientId == clientId).ToList();

        public List<Card> GetUserCards(int clientId) =>
            _cards.Where(c => _accounts.Any(a => a.ClientId == clientId && a.AccountId == c.AccountId)).ToList();

        public List<Loan> GetUserLoans(int clientId) =>
            _loans.Where(l => l.ClientId == clientId).ToList();

        public List<Deposit> GetUserDeposits(int clientId) =>
            _deposits.Where(d => d.ClientId == clientId).ToList();

        public List<Transaction> GetUserTransactions(int clientId) =>
            _transactions.Where(t => _accounts.Any(a => a.ClientId == clientId && a.AccountId == t.AccountId)).ToList();

        public List<FinancialAnalytic> GetUserAnalytics(int clientId) =>
            _analytics.Where(a => a.ClientId == clientId).ToList();

        public List<Client> GetAllClients() => _clients;
        public List<Account> GetAllAccounts() => _accounts;
        public List<Transaction> GetAllTransactions() => _transactions;
        public List<User> GetAllUsers() => new List<User>();

        public Dictionary<string, decimal> GetExpenseAnalytics(int clientId)
        {
            var transactions = GetUserTransactions(clientId)
                .Where(t => t.Amount < 0 && t.CategoryId.HasValue)
                .ToList();

            var result = new Dictionary<string, decimal>();

            // Заглушка для демонстрации
            result["Продукты"] = 15000m;
            result["Транспорт"] = 5000m;
            result["Развлечения"] = 8000m;
            result["Коммунальные услуги"] = 12000m;

            return result;
        }

        public bool MakePayment(int fromAccountId, string toAccount, decimal amount, string description)
        {
            var account = _accounts.FirstOrDefault(a => a.AccountId == fromAccountId);
            if (account == null || account.Balance < amount)
                return false;

            account.Balance -= amount;
            return true;
        }

        public bool MakeTransfer(int fromAccountId, int toAccountId, decimal amount, string description)
        {
            var fromAccount = _accounts.FirstOrDefault(a => a.AccountId == fromAccountId);
            var toAccount = _accounts.FirstOrDefault(a => a.AccountId == toAccountId);

            if (fromAccount == null || toAccount == null || fromAccount.Balance < amount)
                return false;

            fromAccount.Balance -= amount;
            toAccount.Balance += amount;
            return true;
        }
    }
}
