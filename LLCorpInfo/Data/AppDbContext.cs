using LLCorpInfo.Data.Bank;
using LLCorpInfo.Models;
using Microsoft.EntityFrameworkCore;

namespace LLCorpInfo.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            :base(options) { }  

        public DbSet<ll_corpmember> ll_corpmember {  get; set; }
        public DbSet<Account> Account { get; set; }
        public DbSet<Transaction> Transaction { get; set; }
    }
}
