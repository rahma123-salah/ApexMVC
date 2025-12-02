using Apex.Core.Data;
using Apex.Core.Domain.Productss;
using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure.Common.Enums;
using Apex.Service.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Service.Products
{

    public interface IProductService : IQueryableSharedEntityService<Product>, IInsertableEntityService<Product>,
    IUpdatableEntityService<Product>, IDeletableEntityService<Product>
    {
        Product? GetByIdAsync(int id);
        IList<Product> GetByCategoryAsync(ProductCategory? category);
    }
    public class ProductService : SharedEntityServiceBase<Product>, IProductService
    {
        private readonly IRepository<Product> _productRepository;
        public ProductService(
            IRepository<AuditLog> auditLogRepository,
            IRepository<Product> productReprosatory)
            : base(productReprosatory, auditLogRepository)
        {
            _productRepository = productReprosatory;
        }

     

        public Product? GetByIdAsync(int id)
        {
            return  _productRepository.Queryable
                .Include(p => p.Images)
                .Include(p => p.Attributes)
                .FirstOrDefault(p => p.Id == id);
        }

        public IList<Product> GetByCategoryAsync(ProductCategory? category)
        {
            return  _productRepository.Queryable
                .Where(p => p.Category == category)
                .Include(p => p.Images)
                .ToList();
        }

      
    }
}
