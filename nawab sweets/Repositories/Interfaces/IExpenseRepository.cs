using MySql.Data.MySqlClient;
using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories.Interfaces
{
    internal interface IExpenseRepository
    {
        Task<Expenses> GetByIdAsync(int expenseId);
        Task<List<Expenses>> GetAllAsync();
        Task<int> AddAsync(Expenses expense);
        Task UpdateAsync(Expenses expense);
        Task DeleteAsync(int expenseId);
        Task<decimal> GetExpensesTotalAsync(DateTime from, DateTime to);
    }
}
