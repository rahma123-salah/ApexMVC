using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Users
{

    public class Log
    {
         
        public string Message { get; set; } 
        public string MessageTemplate { get; set; } 
        public string Level { get; set; } 
        public DateTimeOffset TimeStamp { get; set; } 
        public string Exception { get; set; } 
        public string Properties { get; set; } 
        public string LogEvent { get; set; }

       
    }
}
