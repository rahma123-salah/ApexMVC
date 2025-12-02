
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Infrastructure.Common.Enums
{
    public enum Periodicity
    {
        [Description("Minute")]
        Minute,
        [Description("Hour")]
        Hour,
        [Description("Day")]
        Day,
        [Description("Week")]
        Week,
        [Description("Month")]
        Month,
        [Description("Year")]
        Year
    }
}
