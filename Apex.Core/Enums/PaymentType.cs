using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Enums
{
    public enum PaymentType
    {
        None = 0,
        Cash = 1,
        Cheque = 2,
        CreditCard = 3,
        ElectronicPurse = 4,
        Invoice = 5,
        Voucher = 6,
        Other = 7
    }
}
