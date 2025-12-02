using System;
using System.Collections.Generic;
using System.Text;

namespace Apex.Service.Infrastructure
{
    public enum MatchMode
    {
        Equals = 1,
        LessThan,
        LessThanOrEquals,
        GreaterThan,
        GreaterThanOrEquals,
        StartsWith,
        StartsWithIgnoreCase,
        Contains,
        ContainsIgnoreCase,
        IsNull,
        IsNotNull
    }

    public class DataManager
    {
        public int RowOffset { get; set; }
        public int PageSize { get; set; }
        public string GlobalFilter { get; set; }
        public IEnumerable<Sort> Sorts { get; set; }
        public IEnumerable<Filter> Filters { get; set; }
    }

    public class DataManagerQueryResult<T>
    {
        public int TotalRecords { get; set; }
        public int TotalFilteredRecords { get; set; }

        public T[] Data { get; set; }
    }

    public class Sort
    {
        public string Field { get; set; }
        public int Order { get; set; }
    }

    public class Filter
    {
        public string Field { get; set; }
        public MatchMode MatchMode { get; set; }
        public object Value { get; set; }
    }
}
