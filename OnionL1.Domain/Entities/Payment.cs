using OnionL1.Domain.Entities.Base;
using OnionL1.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionL1.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public int UserId { get; set;  }    

        public virtual User User { get; set; }  

        public int? PropertyId { get; set; }     

        public virtual Property? Property { get; set; }     

        public decimal Amount { get; set;  }    

        public string Currency { get; set;  }   

        public PaymentType Type { get; set; }       

        public PaymentStatus Status { get; set;  }

        public string PaymentMethod { get; set;  }      

        public string? TransactionId { get; set;  } 

        public string? Description { get; set;  }   

        public DateTime? PaidAt { get; set;  }  

        public string? ErrorMessage { get; set;  }  


    }
}
