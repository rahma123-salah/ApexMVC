using System;
using System.Collections.Generic;
using System.Text;

namespace  Apex.Core.Infrastructure
{
    public interface IActivableEntity
    {
        bool IsActive { get; set; }
    }
}
