using Apex.Core.Domain.Users;
using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure;
using Apex.Core.Infrastructure.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Orders
{
    public class Order : AuditableEntity<int>
    {
        
        public string OrderNumber { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }

        public OrderStatus Status { get; set; }
        public decimal Subtotal { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Total { get; set; }

        public string Currency { get; set; }
        public string Language { get; set; }

        // Shipping information
        public int ShippingAddressId { get; set; }
        public Address ShippingAddress { get; set; }

        public int BillingAddressId { get; set; }
        public Address BillingAddress { get; set; }

        public string ShippingMethod { get; set; }
        public string TrackingNumber { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime? CompletedOn { get; set; }

        // Navigation properties
        public ICollection<OrderItem> OrderItems { get; set; }
        //public ICollection<Payment> Payments { get; set; }
    }

}
