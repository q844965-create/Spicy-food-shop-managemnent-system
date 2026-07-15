using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories.Interfaces
{
    internal interface IEmployeeRepository
    {
       
            Task<Employee> GetByIdAsync(int employeeId);
            Task<List<Employee>> GetAllAsync();
            Task<int> AddAsync(Employee employee);
            Task UpdateAsync(Employee employee);
            Task DeleteAsync(int employeeId);
        }
    }

