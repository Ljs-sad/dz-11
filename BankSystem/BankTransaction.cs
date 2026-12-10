namespace BankSystem
{
    public class BankTransaction
    {
        public DateTime TransactionDate { get; }
        public decimal Amount { get; }

        public BankTransaction(decimal amount)
        {
            TransactionDate = DateTime.Now;
            Amount = amount;
        }

        public override string ToString()
        {
            string operationType = Amount >= 0 ? "Пополнение" : "Снятие";
            return $"{TransactionDate:dd.MM.yyyy HH:mm:ss} | {operationType} : {Math.Abs(Amount):F2}";
        }
    }
}
