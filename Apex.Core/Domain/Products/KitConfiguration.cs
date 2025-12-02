using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Products
{
    public class KitConfiguration : AuditableEntity<int>
    {
        
        public string Name { get; set; } // e.g., "Full Front Kit", "Custom Selection"
        public int VehicleModelCompatibilityId { get; set; }
        public VehicleModelCompatibility VehicleModel { get; set; }

        public ICollection<KitPanel> Panels { get; set; }
        public decimal BasePrice { get; set; }
    }
}
