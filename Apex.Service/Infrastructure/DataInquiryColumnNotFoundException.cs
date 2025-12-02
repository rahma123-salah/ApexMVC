using System;
using System.Collections.Generic;
using System.Text;

namespace Apex.Service.Infrastructure
{
    public class DataInquiryColumnNotFoundException : Exception
    {
        public string ColumnName { get; }

        public DataInquiryColumnNotFoundException(string columnName)
        {
            ColumnName = columnName;
        }
    }
}
