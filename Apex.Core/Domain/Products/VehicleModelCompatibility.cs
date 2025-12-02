using Apex.Core.Domain.Productss;
using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Products
{
    public class VehicleModelCompatibility : AuditableEntity<int>
    {
        
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public string Year { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string Trim { get; set; }
        public string BodyType { get; set; }
    }
}
