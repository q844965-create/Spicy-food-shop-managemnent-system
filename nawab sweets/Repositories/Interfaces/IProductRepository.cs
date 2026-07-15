using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories.Interfaces
{
    internal interface IProductRepository
    {
   
            Task<Product> GetByIdAsync(int productId);
            Task<List<Product>> GetAllAsync();
            Task<List<Product>> GetLowStockAsync(int threshold = 10);
            Task<int> GetLowStockCountAsync(int threshold = 10);
            Task<int> AddAsync(Product product);
            Task UpdateAsync(Product product);
            Task DeleteAsync(int productId);
        }
    }

