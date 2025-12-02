using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.QRcodes
{
    public class WarrantyRegistration : AuditableEntity<int>
    {
        
        public int QRCodeId { get; set; }
        public QRCode QRCode { get; set; }

        // Registered by which B2B installer
        public int RegisteredByUserId { get; set; }
        public User RegisteredByUser { get; set; }

        // End-customer information
        public string CustomerFirstName { get; set; }
        public string CustomerLastName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }

        // Vehicle information
        public string VehicleVIN { get; set; }
        public string VehicleMake { get; set; }
        public string VehicleModel { get; set; }
        public string VehicleYear { get; set; }
        public string VehicleTrim { get; set; }

        public DateTime RegistrationDate { get; set; }
        public DateTime WarrantyStartDate { get; set; }
        public DateTime WarrantyEndDate { get; set; }

        public string CertificateNumber { get; set; }
        public bool IsActive { get; set; }
    }
}
