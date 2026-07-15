using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories.Interfaces
{
    internal interface ICustomerRepository
    {
        Task<Customer> GetByIdAsync(int customerId);
        Task<List<Customer>> GetAllAsync();
        Task<int> AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task DeleteAsync(int customerId);
        Task<int> GetTotalCustomersAsync();
        Task<List<CustomerCredit>> GetOutstandingCreditsAsync();
    }
}

