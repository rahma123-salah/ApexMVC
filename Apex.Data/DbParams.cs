using Apex.Core.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Data
{
    public class DbParams
    {
        public Func<User> GetCurrentUserCallback { get; set; }
    }
}
