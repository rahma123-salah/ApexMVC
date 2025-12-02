using Apex.Core.Domain.Productss;
using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Products
{
    public class ProductImage : AuditableEntity<int>
    {


            public int ProductId { get; set; }
            public string ImageUrl { get; set; } = string.Empty;
            public string AltText { get; set; } = string.Empty;
            public int SortOrder { get; set; }

            public virtual Product Product { get; set; } = null!;

           
        
    }
}
