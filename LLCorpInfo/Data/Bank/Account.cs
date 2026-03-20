using System.ComponentModel.DataAnnotations.Schema;

namespace LLCorpInfo.Data.Bank
{

    public class Account
    {
       
            public int AccountId { get; set; }
            public string CustomerName { get; set; }
            public decimal Balance { get; set; }
            public DateTime CreatedDate { get; set; }
        
    }
}
