using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Apex.Core.Infrastructure
{
    public interface ITrialSetting
    {
        bool IsActivationRequired { get; }
        int TrialDaysCount { get; }
    }

    public class DefaultTrialSetting : ITrialSetting
    {
        public bool IsActivationRequired => true;

        public int TrialDaysCount => 91;
    }
}
