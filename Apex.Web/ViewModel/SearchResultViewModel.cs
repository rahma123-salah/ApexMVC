namespace Apex.Web.ViewModel
{
    public class SearchResultViewModel
    {
        public object Key { get; set; }
#pragma warning disable CA1056 // Uri properties should not be strings
        public string Url { get; set; }
#pragma warning restore CA1056 // Uri properties should not be strings
        public string Text { get; set; }
        public string Title { get; set; }
    }
}
