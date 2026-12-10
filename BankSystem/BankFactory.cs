namespace BankSystem
{
    public class BankFactory
    {
        private Dictionary<string, BankAccount> _accounts = new Dictionary<string, BankAccount>();

        public string CreateAccount(decimal balance, AccountType accountType)
        {
            BankAccount account = new BankAccount(balance, accountType);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public string CreateAccount(decimal balance)
        {
            BankAccount account = new BankAccount(balance);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public string CreateAccount(AccountType accountType)
        {
            BankAccount account = new BankAccount(accountType);
            _accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public BankAccount? GetAccount(string accountNumber)
        {
            if (_accounts.TryGetValue(accountNumber, out BankAccount? account))
            {
                return account;
            }
            else
            {
                throw new ArgumentException("Счёт с таким номером не найден.");
            }
        }

        public void CloseAccount(string accountNumber)
        {
            if (_accounts.ContainsKey(accountNumber))
            {
                _accounts.Remove(accountNumber);
                Console.WriteLine($"Счёт {accountNumber} успешно закрыт.");
            }
            else
            {
                throw new ArgumentException("Счёт с таким номером не найден.");
            }
        }
    }
}
