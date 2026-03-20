using LLCorpInfo.Data;
using LLCorpInfo.Data.Bank;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LLCorpInfo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {

        private readonly AppDbContext _context;
        public AccountsController(AppDbContext context)
        {
            _context = context;
        }


        [HttpPost]
        public IActionResult CReateAccount(Account acc)
        {
            _context.Account.Add(acc);
            _context.SaveChanges();

            return Ok(acc);
        }

        [HttpGet]
        public IActionResult GetAccounts()
        {
            var data = _context.Account.ToList();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetAccount(int id)
        {
            var acc = _context.Account.Find(id);

            if (acc == null)
                return NotFound();

            return Ok(acc);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateAccount(int id, Account model)
        {
            var acc = _context.Account.Find(id);

            if (acc == null)
                return NotFound();

            acc.CustomerName = model.CustomerName;

            _context.SaveChanges();

            return Ok(acc);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAccount(int id)
        {
            var acc = _context.Account.Find(id);

            if (acc == null)
                return NotFound();

            _context.Account.Remove(acc);
            _context.SaveChanges();

            return Ok("Deleted");
        }
    }
}
