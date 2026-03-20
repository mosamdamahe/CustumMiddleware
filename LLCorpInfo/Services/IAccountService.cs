using LLCorpInfo.Data;
using LLCorpInfo.Data.Bank;

namespace LLCorpInfo.Services
{
    public class IAccountService :IAcoountRepository
    {
        private readonly AppDbContext _context;

        public IAccountService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Account> GetAccount(int id)
        {
            return await _context.Account.FindAsync(id);
        }

        public async Task UpdateAccount(Account account)
        {
            _context.Account.Update(account);
            await _context.SaveChangesAsync();
        }

        public async Task AddTransaction(Transaction transaction)
        {
            await _context.Transaction.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }
    }
}
