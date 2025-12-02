using Apex.Core.Infrastructure.Common.Enums;

namespace Apex.Web.ViewModel.Products
{
    public class ProductCardViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;
        public ProductCategory Category { get; set; }
        public decimal Price { get; set; }
        public decimal? CompareAtPrice { get; set; }
        public string MainImageUrl { get; set; } = "/placeholder.svg";
        public bool InStock { get; set; }
    }
}
