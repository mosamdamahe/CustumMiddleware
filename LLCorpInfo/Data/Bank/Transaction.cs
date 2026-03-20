namespace LLCorpInfo.Data.Bank
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } // Credit / Debit
        public DateTime Date { get; set; }
    }
}
