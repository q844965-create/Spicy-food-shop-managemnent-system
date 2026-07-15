using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories.Interfaces
{
 
        
        internal interface ISupplierRepository
        {
            Task<Supplier> GetByIdAsync(int supplierId);
            Task<List<Supplier>> GetAllAsync();
            Task<int> AddAsync(Supplier supplier);
            Task UpdateAsync(Supplier supplier);
            Task DeleteAsync(int supplierId);
        }
    }
