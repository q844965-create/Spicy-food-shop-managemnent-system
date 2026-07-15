using nawab_sweets.Model_classes;
using nawab_sweets.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Services
{
    internal class EmployeeService
    {
        private readonly IEmployeeRepository _employeeRepo;

        public EmployeeService(IEmployeeRepository employeeRepo) => _employeeRepo = employeeRepo;

        public Task<Employee> GetEmployeeAsync(int employeeId) => _employeeRepo.GetByIdAsync(employeeId);
        public Task<List<Employee>> GetAllEmployeesAsync() => _employeeRepo.GetAllAsync();

        public async Task<int> CreateEmployeeAsync(Employee cust)
        {
            if (string.IsNullOrWhiteSpace(cust.EmployeeName))
                throw new ArgumentException("Employee name is required.");
            if (cust.EmployeeSalary <=0 )
                throw new ArgumentException("Employee Salary must be greater than zero.");

            if (!string.IsNullOrWhiteSpace(cust.EmployeePhone) && (cust.EmployeePhone.Length != 11 || !cust.EmployeePhone.All(char.IsDigit)))
                throw new ArgumentException("Phone number must be 11 digits.");



            return await _employeeRepo.AddAsync(cust);
        }

    }
}
