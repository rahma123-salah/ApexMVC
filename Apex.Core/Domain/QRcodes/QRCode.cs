
using Apex.Core.Domain.Products;
using Apex.Core.Domain.Productss;
using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure;
using Apex.Core.Infrastructure.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.QRcodes
{
    public class QRCode : AuditableEntity<int>
    {
        
        public string Code { get; set; } // Unique QR code string
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public QRCodeStatus Status { get; set; } // Generated, Assigned, Activated, Used
        public string BatchNumber { get; set; }
        public DateTime GeneratedOn { get; set; }
        public DateTime? AssignedOn { get; set; }
        public DateTime? ActivatedOn { get; set; }

        // For B2B rolls - which installer purchased this code
        public int? PurchasedByUserId { get; set; }
        public User PurchasedByUser { get; set; }

        // Navigation properties
        public WarrantyRegistration WarrantyRegistration { get; set; }
    }

}
