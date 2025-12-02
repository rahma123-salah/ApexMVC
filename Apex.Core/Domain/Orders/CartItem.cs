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
    public class CartItem : AuditableEntity<int>
    {
        
        public int ShoppingCartId { get; set; }
        public ShoppingCart ShoppingCart { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int? ProductVariationId { get; set; }
        public ProductVariation ProductVariation { get; set; }

        public int Quantity { get; set; }
        public string CustomKitData { get; set; } // JSON for custom kit configurations
    }
}
