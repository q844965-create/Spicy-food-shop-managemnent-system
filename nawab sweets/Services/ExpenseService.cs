using nawab_sweets.Model_classes;
using nawab_sweets.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Services
{
    internal class ExpenseService
    {
        private readonly IExpenseRepository _expenseRepo;

        public ExpenseService(IExpenseRepository expenseRepo) => _expenseRepo = expenseRepo;

        public Task<Expenses> GetExpenseAsync(int expenseId) => _expenseRepo.GetByIdAsync(expenseId);
        public Task<List<Expenses>> GetAllExpensesAsync() => _expenseRepo.GetAllAsync();

        public async Task<int> CreateExpenseAsync(Expenses exp)
        {
            if (exp.ExpenseAmount<=0)
                throw new ArgumentException("Expense name is required.");
            if (exp.ExpenseDate == null)
                exp.ExpenseDate = DateTime.Now;
                



            return await _expenseRepo.AddAsync(exp);
        }

    }
}
