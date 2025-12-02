using Apex.Core.Domain.Orders;
using Apex.Core.Domain.QRcodes;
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
    public class B2BUser : AuditableEntity<int>
    {

        public int UserId { get; set; }
        public bool IsApproved { get; set; }
        public DateTime RegistrationDate { get; set; }
        public User User { get; set; }


        public string BusinessName { get; set; }
        public string BusinessRegistrationNumber { get; set; }
        public string TaxNumber { get; set; }
        public BusinessStatus Status { get; set; } // Pending, Approved, Rejected
        public string ContactPersonName { get; set; }
        public string ContactPersonPhone { get; set; }

        public DateTime? ApprovedOn { get; set; }
        public string ApprovedBy { get; set; }

        // Navigation properties
        public ICollection<WarrantyRegistration> WarrantyRegistrations { get; set; }
        public ICollection<B2BOrder> B2BOrders { get; set; }
    }
}
