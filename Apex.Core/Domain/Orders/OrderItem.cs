using Apex.Core.Domain.Products;
using Apex.Core.Domain.Productss;
using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Orders
{
    public class OrderItem : AuditableEntity<int>
    {
        
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int? ProductVariationId { get; set; }
        public ProductVariation ProductVariation { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }

        // For custom kits
        public string CustomKitConfiguration { get; set; } // JSON of selected panels
    }
}
