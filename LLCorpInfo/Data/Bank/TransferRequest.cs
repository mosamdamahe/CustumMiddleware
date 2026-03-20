namespace LLCorpInfo.Data.Bank
{
    public class TransferRequest
    {
        public int FromAccountId { get; set; }

        public int ToAccountId { get; set; }

        public decimal Amount { get; set; }
    }
}
