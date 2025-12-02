using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Orders
{
    public class B2BOrder : Order
    {
        public string PurchaseOrderNumber { get; set; }
        public string BusinessNotes { get; set; }
        public bool IsUrgent { get; set; }
    }
}
