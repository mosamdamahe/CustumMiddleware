using System.ComponentModel.DataAnnotations;

namespace LLCorpInfo.Models
{
    public class ll_corpmember
    {
        
            // id, acLicNo, corpId, currentKeyCount, totalKeyCount, licExpiryDate, createdDate, password, allocatorName, orderDetails_Ipo, asmName, leaseDayInterval, leaseRetryCounter, epsEdition
            [Key]
            public int? id { get; set; }

            public string corpId { get; set; }
            public string acLicNo { get; set; }

            public int currentKeyCount { get; set; }
            public int totalKeyCount { get; set; }

            public int leaseDayInterval { get; set; }

            public DateTime? LicExpiryDate { get; set; }
            public string password { get; set; }

            public bool? is_PasswordActive { get; set; }
            public int DisableCount { get; set; }
            public string CorpType { get; set; }

        
    }
}
