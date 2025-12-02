using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure;
using Apex.Core.Infrastructure.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Users
{
    public class Address : AuditableEntity<int>
    {
        
        public int UserId { get; set; }
        public User User { get; set; }

        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
        public AddressType AddressType { get; set; }
        public bool IsDefault { get; set; }
    }
}
