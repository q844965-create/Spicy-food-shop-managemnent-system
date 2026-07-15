using nawab_sweets.Model_classes;
using nawab_sweets.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Services
{
    internal class SupplierService
    {
        private readonly ISupplierRepository _supplierRepo;

        public SupplierService(ISupplierRepository supplierRepo) => _supplierRepo = supplierRepo;

        public Task<Supplier> GetSupplierAsync(int supplierId) => _supplierRepo.GetByIdAsync(supplierId);
        public Task<List<Supplier>> GetAllSuppliersAsync() => _supplierRepo.GetAllAsync();

        public async Task<int> CreateSupplierAsync(Supplier cust)
        {
            if (string.IsNullOrWhiteSpace(cust.SupplierName))
                throw new ArgumentException("Supplier name is required.");

            if (!string.IsNullOrWhiteSpace(cust.SupplierPhone) && (cust.SupplierPhone.Length != 11 || !cust.SupplierPhone.All(char.IsDigit)))
                throw new ArgumentException("Phone number must be 11 digits.");

            return await _supplierRepo.AddAsync(cust);
        }

    }
}
