using LLCorpInfo.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LLCorpInfo.Data.Bank;

namespace LLCorpInfo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TransactionController(AppDbContext Context)
        {
            _context = Context;
        }
        [HttpPost("credit")]

        public IActionResult Credit(int accountId, decimal amount)
        {
            var acc = _context.Account.Find(accountId);

            if (acc == null)
                return NotFound();

            acc.Balance += amount;

            Transaction t = new Transaction()
            {
                AccountId = accountId,
                Amount = amount,
                Type = "Credit",
                Date = DateTime.Now
            };

            _context.Transaction.Add(t);
            _context.SaveChanges();

            return Ok(acc);
        }

        [HttpPost("debit")]
        public IActionResult Debit(int accountId, decimal amount)
        {
            var acc = _context.Account.Find(accountId);

            if (acc == null)
                return NotFound();

            if (acc.Balance < amount)
                return BadRequest("Insufficient Balance");

            acc.Balance -= amount;

            Transaction t = new Transaction()
            {
                AccountId = accountId,
                Amount = amount,
                Type = "Debit",
                Date = DateTime.Now
            };

            _context.Transaction.Add(t);
            _context.SaveChanges();

            return Ok(acc);
        }
    }
}
