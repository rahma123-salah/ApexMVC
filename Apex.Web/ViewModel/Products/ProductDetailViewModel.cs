using Apex.Core.Infrastructure.Common.Enums;

namespace Apex.Web.ViewModel.Products
{
    public class ProductDetailViewModel
    {
        public int Id { get; set; }
        public ProductCategory Category { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? CompareAtPrice { get; set; }
        public bool InStock { get; set; }
        public List<string> Features { get; set; } = new List<string>();
        public Dictionary<string, string> Specifications { get; set; } = new Dictionary<string, string>();
        public List<ImageViewModel> Images { get; set; } = new List<ImageViewModel>();
        public List<KeyValuePair<string, string>> Attributes { get; set; } = new List<KeyValuePair<string, string>>();
    }
}
