using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Products
{
    public class KitPanel : AuditableEntity<int>
    {
        
        public int KitConfigurationId { get; set; }
        public KitConfiguration KitConfiguration { get; set; }

        public string PanelName { get; set; } // e.g., "Full Hood", "Front Bumper", "Side Mirrors"
        public string DiagramReference { get; set; }
        public bool IsIncluded { get; set; }
        public decimal AdditionalPrice { get; set; }
    }
}
