using Apex.Core.Domain.Productss;
using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Products
{
    public class ProductAttribute : AuditableEntity<int>
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;

        public virtual Product Product { get; set; } = null!;

    }

}
