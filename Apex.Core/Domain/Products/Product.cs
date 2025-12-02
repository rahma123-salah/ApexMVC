using Apex.Core.Domain.Products;
using Apex.Core.Domain.QRcodes;
using Apex.Core.Infrastructure;
using Apex.Core.Infrastructure.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Productss
{
    public class Product:AuditableEntity<int>
    {

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string SKU { get; set; } = string.Empty;

        public ProductType ProductType { get; set; }
        public ProductCategory Category { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal B2CPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal B2BPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CompareAtPrice { get; set; }

        public int StockQuantity { get; set; } = 0;
        public bool TrackQuantity { get; set; }
        public bool AllowBackorder { get; set; }

        public string MainImageUrl { get; set; } = string.Empty;
        public string MetaTitle { get; set; } = string.Empty;
        public string MetaDescription { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public virtual ICollection<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>();
        public virtual ICollection<ProductVariation> Variations { get; set; } = new List<ProductVariation>();
        public virtual ICollection<VehicleModelCompatibility> VehicleCompatibilities { get; set; } = new List<VehicleModelCompatibility>();

        // Computed properties for your views
        [NotMapped]
        public decimal Price => B2CPrice; // Use B2C price for public site

        [NotMapped]
        public bool InStock => !TrackQuantity || StockQuantity > 0;

        [NotMapped]
        public bool HasDiscount => CompareAtPrice.HasValue && CompareAtPrice > B2CPrice;

        [NotMapped]
        public decimal DiscountAmount => HasDiscount ? (CompareAtPrice.Value - B2CPrice) : 0;

        // For view compatibility
        [NotMapped]
        public string LongDescription { get; set; } = string.Empty;

        [NotMapped]
        public List<string> Features { get; set; } = new List<string>();

        [NotMapped]
        public Dictionary<string, string> Specifications { get; set; } = new Dictionary<string, string>();
    }
}
