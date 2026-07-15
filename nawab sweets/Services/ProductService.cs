using nawab_sweets.Model_classes;
using nawab_sweets.Repositories.Interfaces;
using nawab_sweets.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Services
{
    internal class ProductService
    {
        private readonly IProductRepository _productRepo;

        public ProductService(IProductRepository productRepo) => _productRepo = productRepo;

        public Task<Product> GetProductAsync(int productId) => _productRepo.GetByIdAsync(productId);
        public Task<List<Product>> GetAllProductsAsync() => _productRepo.GetAllAsync();

        public async Task<int> CreateProductAsync(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.ProductName))
                throw new ArgumentException("Product name is required.");
            if (product.ProductPrice <= 0)
                throw new ArgumentException("Product price must be greater than zero.");
            if (product.ProductStock < 0)
                throw new ArgumentException("Product stock cannot be negative.");

            return await _productRepo.AddAsync(product);
        }

        public bool IsInStock(Product product, int requestedQuantity) =>
            product.ProductStock >= requestedQuantity;
    }
}
