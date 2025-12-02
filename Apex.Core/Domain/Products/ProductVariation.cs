using Apex.Core.Domain.Productss;
using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Products
{
    public class ProductVariation : AuditableEntity<int>
    {
        
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public string VariationName { get; set; } // e.g., "20% Ceramic", "35% Carbon"
        public string SKU { get; set; }
        public decimal B2CPrice { get; set; }
        public decimal B2BPrice { get; set; }
        public int StockQuantity { get; set; }

        //public ICollection<VariationAttribute> Attributes { get; set; }
    }

}
