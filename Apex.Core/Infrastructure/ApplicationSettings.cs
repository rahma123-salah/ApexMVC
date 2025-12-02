using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Apex.Core.Infrastructure
{
    public static class ApplicationSettings
    {
        #region Active Directory
        public static string ActivedirectoryServer => ConfigurationManager.AppSettings["ActivedirectoryServerPath"];
        public static string ActivedirectoryServerSecured => ConfigurationManager.AppSettings["ActivedirectoryServerPathSecured"];
        //public static string ActivedirectoryDomain => ConfigurationManager.AppSettings["ActivedirectoryDomain"];
        //public static string LoginType => ConfigurationManager.AppSettings["LoginType"]; // (1=>AD ) (2=>Normal)
        #endregion
    }
}
