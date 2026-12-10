using BankSystem;

namespace MetodichkaTumakov.Tests
{
    public class BankAccountTests
    {
        //Проверить два файла тестов
        //поправить мейн, чтобы тесты запускались

        [Fact]
        public void Deposit_ValidAmount_ShouldIncreaseBalance()
        {
            // Arrange
            decimal initialBalance = 1000m;
            decimal depositAmount = 500m;
            BankAccount account = new BankAccount(initialBalance, AccountType.Current);
            // Act
            account.Deposit(depositAmount);
            // Assert
            decimal expectedBalance = initialBalance + depositAmount;
            Assert.Equal(expectedBalance, account.GetBalance());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-500)]
        public void Deposit_ZeroAndNegative_ShouldIncreaseBalance(decimal depositAmount)
        {
            decimal initialBalance = 1000m;
            BankAccount account = new BankAccount(initialBalance, AccountType.Current);

            account.Deposit(depositAmount);

            Assert.Equal(initialBalance, account.GetBalance());
        }

        [Theory]
        [InlineData(500)]
        public void Withdraw_ValidAmount_ShouldIncreaseBalance(decimal withdrawAmount)
        {
            decimal initialBalance = 1000m;
            BankAccount account = new BankAccount(initialBalance, AccountType.Current);

            account.Withdraw(withdrawAmount);

            decimal expectedBalance = initialBalance - withdrawAmount;
            Assert.Equal(expectedBalance, account.GetBalance());
        }

        [Fact]
        public void Withdraw_AmountGreaterThanBalance_ShouldNotChangeBalance()
        {
            decimal initialBalance = 1000m;
            decimal withdrawAmount = 1500m;
            BankAccount account = new BankAccount(initialBalance, AccountType.Current);

            account.Withdraw(withdrawAmount);

            decimal expectedBalance = initialBalance;
            Assert.Equal(expectedBalance, account.GetBalance());
        }

        [Fact]
        public void FromAccountToAccount_SufficientFunds_DesreasesSenderBalance()
        {
            decimal transferAmount = 500m;
            BankAccount sender = new BankAccount(1000m, AccountType.Current);
            BankAccount receiver = new BankAccount(500m, AccountType.Current);

            receiver.FromAccountToAccount(sender, transferAmount);

            Assert.Equal(500m, sender.GetBalance());
            Assert.Equal(1000m, receiver.GetBalance());
        }

        [Fact]
        public void FromAccountToAccount_InsufficientFunds_ShouldNotChangeBalance()
        {
            decimal transferAmount = 1500m;
            BankAccount sender = new BankAccount(1000m, AccountType.Current);
            BankAccount receiver = new BankAccount(500m, AccountType.Current);

            receiver.FromAccountToAccount(sender, transferAmount);

            Assert.Equal(1000m, sender.GetBalance());
            Assert.Equal(500m, receiver.GetBalance());
        }

        [Fact]
        public void Dispose_CreateFile_ShouldCreateFile()
        {
            decimal initialBalance = 1000m;
            BankAccount account = new BankAccount(initialBalance, AccountType.Current);

            string expectedFilePath = $"transactions_{account.AccountNumber}.txt";

            if (File.Exists(expectedFilePath))
            {
                File.Delete(expectedFilePath);
            }

            account.Dispose();

            Assert.True(File.Exists(expectedFilePath));


            if (File.Exists(expectedFilePath))
            {
                File.Delete(expectedFilePath);
            }
        }

        [Fact]
        public void Equals_SameAccount_ReturnsTrue()
        {
            decimal initialBalance = 1000m;
            BankAccount account = new BankAccount(initialBalance, AccountType.Current);

            bool result = account.Equals(account);

            Assert.True(result);
        }

        [Fact]
        public void Equals_DifferentAccount_ReturnsFalse()
        {
            decimal initialBalance = 1000m;
            BankAccount account1 = new BankAccount(initialBalance, AccountType.Current);
            BankAccount account2 = new BankAccount(initialBalance, AccountType.Current);

            bool result = account1.Equals(account2);

            Assert.False(result);
        }

        [Fact]
        public void Equals_NullAccount_ReturnsFalse()
        {
            decimal initialBalance = 1000m;
            BankAccount account1 = new BankAccount(initialBalance, AccountType.Current);
            BankAccount account2 = null;

            bool result = account1.Equals(account2);

            Assert.False(result);
        }

        [Fact]
        public void GetHashCode_SameAccount_ReturnsSameHashCode()
        {
            decimal initialBalance = 1000m;
            BankAccount account = new BankAccount(initialBalance, AccountType.Current);

            int hashCode1 = account.GetHashCode();
            int hashCode2 = account.GetHashCode();

            Assert.Equal(hashCode1, hashCode2);
        }

        [Fact]
        public void GetHashCode_DifferentAccount_ReturnsDifferentHashCode()
        {
            decimal initialBalance = 1000m;
            BankAccount account1 = new BankAccount(initialBalance, AccountType.Current);
            BankAccount account2 = new BankAccount(initialBalance, AccountType.Current);

            int hashCode1 = account1.GetHashCode();
            int hashCode2 = account2.GetHashCode();

            Assert.NotEqual(hashCode1, hashCode2);
        }

        [Fact]
        public void GetHashCode_NullAccount_ReturnsZero()
        {
            BankAccount account = null;
            int hashCode = account?.GetHashCode() ?? 0;

            Assert.Equal(0, hashCode);
        }

        [Fact]
        public void ToString_ShouldReturnFormattedString()
        {
            decimal initialBalance = 1000m;
            BankAccount account = new BankAccount(initialBalance, AccountType.Current);

            string expectedString = $"Номер счета: {account.AccountNumber}\nТип счета: {account.AccountType}\nБаланс: {account.GetBalance()}";
            string actualString = account.ToString();

            Assert.Equal(expectedString, actualString);
        }

        [Fact]
        public void DumpToScreen_ShouldPrintAccountDetails()
        {
            decimal initialBalance = 1000m;
            BankAccount account = new BankAccount(initialBalance, AccountType.Current);

            var originalConsoleOut = Console.Out;
            try
            {
                using (var sw = new StringWriter())
                {
                    Console.SetOut(sw);
                    account.DumpToScreen();
                    string expectedOutput = $"Номер счета: {account.AccountNumber}" +
                                            $"\nТип счета: {account.AccountType}" +
                                            $"\nБаланс: {account.GetBalance()}" +
                                            $"\nТранзакции:\r\n";
                    string actualOutput = sw.ToString();
                    Assert.Equal(expectedOutput, actualOutput);
                }
            }
            finally
            {

                Console.SetOut(originalConsoleOut);
            }
        }

    }
}
