using BankSystem;

namespace MetodichkaTumakov.Tests
{
    public class BankFactoryTests
    {
        [Theory]
        [InlineData(1000, AccountType.Current)]
        public void CreateAccount_ValidAccountType_ReturnsAccount(decimal initialBalance, AccountType accountType)
        {
            var factory = new BankFactory();

            string accountNumber = factory.CreateAccount(initialBalance, accountType);

            var account = factory.GetAccount(accountNumber);

            Assert.NotNull(account);
            Assert.Equal(initialBalance, account.GetBalance());
            Assert.Equal(accountType, account.AccountType);
        }

        [Theory]
        [InlineData(AccountType.Current)]
        public void CreateAccount_ValidAccountType_ReturnsAccountWithType(AccountType accountType)
        {
            var factory = new BankFactory();
            
            string accountNumber = factory.CreateAccount(accountType);
            var account = factory.GetAccount(accountNumber);

            Assert.NotNull(account);
            Assert.Equal(accountType, account.AccountType);
        }

        [Theory]
        [InlineData(1000)]
        public void CreateAccount_ValidInitialBalance_ReturnsAccountWithBalance(decimal initialBalance)
        {
            var factory = new BankFactory();
            var accountType = AccountType.Current;
            string accountNumber = factory.CreateAccount(initialBalance, accountType);

            var account = factory.GetAccount(accountNumber);

            Assert.NotNull(account);
            Assert.Equal(initialBalance, account.GetBalance());
        }

        [Fact]
        public void GetAccount_ExistingAccountNumber_ReturnsAccount()
        {
            var factory = new BankFactory();
            var accountType = AccountType.Current;
            var accountNumber = factory.CreateAccount(accountType);

            var account = factory.GetAccount(accountNumber);

            Assert.NotNull(account);
            Assert.Equal(accountNumber, account.AccountNumber);
        }

        [Fact]
        public void CloseAccount_ExistingAccountNumber_ClosesAccount()
        {
            var factory = new BankFactory();
            var accountType = AccountType.Current;
            var accountNumber = factory.CreateAccount(accountType);

            factory.CloseAccount(accountNumber);

            Assert.Throws<ArgumentException>(() => factory.GetAccount(accountNumber));
        }
    }
}
