using LLCorpInfo.Data.Bank;

namespace LLCorpInfo.Services
{
    public interface IAcoountRepository
    {
        Task<Account> GetAccount(int id);

        Task UpdateAccount(Account account);

        Task AddTransaction(Transaction transaction);
    }
}
