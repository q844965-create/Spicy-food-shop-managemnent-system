using nawab_sweets.Model_classes;
using nawab_sweets.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nawab_sweets.Repositories.Interfaces;

namespace nawab_sweets.Services
{
    internal class CustomerService
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerService(ICustomerRepository customerRepo) => _customerRepo = customerRepo;

        public Task<Customer> GetCustomerAsync(int customerId) => _customerRepo.GetByIdAsync(customerId);
        public Task<List<Customer>> GetAllCustomersAsync() => _customerRepo.GetAllAsync();

        public async Task<int> CreateCustomerAsync(Customer cust)
        {
            if (string.IsNullOrWhiteSpace(cust.CustomerName))
                throw new ArgumentException("Customer name is required.");

            if (!string.IsNullOrWhiteSpace(cust.CustomerPhone) && (cust.CustomerPhone.Length != 11 || !cust.CustomerPhone.All(char.IsDigit)))
                throw new ArgumentException("Phone number must be 11 digits.");

            return await _customerRepo.AddAsync(cust);
        }

    }
}

