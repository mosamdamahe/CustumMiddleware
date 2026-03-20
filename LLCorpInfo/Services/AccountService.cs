using LLCorpInfo.Data;
using LLCorpInfo.Data.Bank;

namespace LLCorpInfo.Services
{
    public class AccountService
    {
        
            private readonly AppDbContext _context;

            public AccountService(AppDbContext context)
            {
                _context = context;
            }

            public async Task TransferMoney(TransferRequest req)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                var from = await _context.Account.FindAsync(req.FromAccountId);
                var to = await _context.Account.FindAsync(req.ToAccountId);

                if (from.Balance < req.Amount)
                    throw new Exception("Insufficient balance");

                from.Balance -= req.Amount;
                to.Balance += req.Amount;

                await _context.SaveChangesAsync();

                await _context.Transaction.AddAsync(new Transaction
                {
                    AccountId = from.AccountId,
                    Amount = req.Amount,
                    Type = "Debit",
                    Date = DateTime.Now
                });

                await _context.Transaction.AddAsync(new Transaction
                {
                    AccountId = to.AccountId,
                    Amount = req.Amount,
                    Type = "Credit",
                    Date = DateTime.Now
                });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
        
    }
}
