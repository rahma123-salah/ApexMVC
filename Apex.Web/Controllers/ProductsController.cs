using Apex.Core.Domain.Productss;
using Apex.Core.Infrastructure.Common.Enums;
using Apex.Data;
using Apex.Service.Products;
using Apex.Web.ViewModel.DataTable;
using Apex.Web.ViewModel.Products;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace Apex.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductsController(IProductService productService,IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            // Check if we have products in database
            var dbProducts = _productService.GetAll().ToList();

            if (!dbProducts.Any())
            {
                // Create test data if no products in database
                var testProducts = new List<ProductCardViewModel>
        {
            new() {
                Id = 1,
                Name = "Premium PPF Kit",
                Category = 0,
                Price = 2999.99m,
                CompareAtPrice = 3499.99m,
                MainImageUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                InStock = true
            },
            new() {
                Id = 2,
                Name = "Ceramic Pro Coating",
                Category = (ProductCategory)1,
                Price = 1999.99m,
                MainImageUrl = "https://images.unsplash.com/photo-1507136566006-cfc505b114fc?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                InStock = true
            },
            new() {
                Id = 3,
                Name = "Ultra Tint Film",
                Category =(ProductCategory) 2,
                Price = 799.99m,
                CompareAtPrice = 999.99m,
                MainImageUrl = "https://images.unsplash.com/photo-1549399542-7e3f8b79c341?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                InStock = true
            },
            new() {
                Id = 4,
                Name = "Safety Guard Film",
                Category = (ProductCategory) 3,
                Price = 1299.99m,
                MainImageUrl = "https://images.unsplash.com/photo-1553440569-bcc63803a83d?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                InStock = true
            },
            new() {
                Id = 5,
                Name = "Stealth PPF",
                Category = 0,
                Price = 3999.99m,
                MainImageUrl = "https://images.unsplash.com/photo-1555212697-194d092e3b8f?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                InStock = true
            },
            new() {
                Id = 6,
                Name = "Ceramic Coating Plus",
                Category = (ProductCategory) 2,
                Price = 2499.99m,
                CompareAtPrice = 2999.99m,
                MainImageUrl = "https://images.unsplash.com/photo-1580273916550-e323be2ae537?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                InStock = true
            },
        };

                var vmt = new ProductsIndexViewModel
                {
                    Products = testProducts
                };

                return View(vmt);
            }

            // Use real data from database
            var vm = new ProductsIndexViewModel
            {
                Products = dbProducts.Select(p => new ProductCardViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    Category = p.Category,
                    Price = p.Price,
                    CompareAtPrice = p.CompareAtPrice,
                    MainImageUrl = !string.IsNullOrEmpty(p.MainImageUrl)
                        ? p.MainImageUrl
                        : (p.Images.Any() ? p.Images.First().ImageUrl : "https://images.unsplash.com/photo-1503376780353-7e6692767b70?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80"),
                    InStock = p.InStock || (p.StockQuantity ) > 0
                }).ToList()
            };

            return View(vm);
        }
        public async Task<IActionResult> Details(int id)
        {
            var product =  _productService.GetByIdAsync(id);
            if (product == null) return NotFound();

            var vm = new ProductDetailViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Category = product.Category,
                Description = product.Description,
                LongDescription = product.LongDescription,
                Price = product.Price,
                CompareAtPrice = product.CompareAtPrice,
                InStock = product.InStock,
                Features = product.Features ?? new System.Collections.Generic.List<string>(),
                Specifications = product.Specifications ?? new System.Collections.Generic.Dictionary<string, string>(),
                Images = product.Images.OrderBy(i => i.SortOrder).Select(i => new ImageViewModel { Url = i.ImageUrl, Alt = i.AltText }).ToList(),
                Attributes = product.Attributes.Select(a => new KeyValuePair<string, string>(a.Name, a.Value)).ToList()
            };

            return View(vm);
        }
    

        // Helper method to get products by category
        public async Task<IActionResult> Category(string category)
        {
            if (!Enum.TryParse<ProductCategory>(category, true, out var categoryEnum))
            {
                return NotFound();
            }

            var products =  _productService.GetAll()
                .Where(p => p.Category == categoryEnum && (p.StockQuantity > 0 || !p.TrackQuantity))
                .ToList();

            ViewBag.CategoryName = category;
            return View("Index", products);
        }
    }

}


