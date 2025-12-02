using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Apex.Core.Infrastructure
{
    public interface IProductVariation
    {
        Guid Id { get; }
        string ProductName { get; }
        string ProductCode { get; }
        char VariationCode { get; }
        Type TrialSetting { get; }
    }
}
