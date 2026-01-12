using OnionL1.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionL1.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; set;  }  
        public string LastName { get; set; }
        public string Email { get; set; }       
        public string PasswordHash { get; set; }        
        public string? PhoneNumber { get; set; }    
        public string? ProfileImageUrl { get; set; }    
        public UserRole Role { get; set;  }



    }
}
