using nawab_sweets.Repositories;
using nawab_sweets.Repositories.Interfaces;
using nawab_sweets.Model_classes;
using System;
using System.Threading.Tasks;

namespace nawab_sweets.Services
{
    public class FinanceSummary
    {
        public decimal Sales           { get; set; }
        public decimal Expenses        { get; set; }
        public decimal CostOfGoodsSold { get; set; }
        public decimal Profit          { get; set; }
    }

    public class FinanceService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IExpenseRepository _expenseRepo;
        private readonly IProductRepository _productRepo;
        private readonly ICustomerRepository _customerRepo;

        public FinanceService()
        {
            _orderRepo = new OrderRepository();
            _expenseRepo = new ExpenseRepository();
            _productRepo = new ProductRepository();
            _customerRepo = new CustomerRepository();
        }

        public async Task<decimal> GetSalesTotalAsync(DateTime from, DateTime to)
        {
            return await _orderRepo.GetSalesTotalAsync(from, to);
        }

        public async Task<decimal> GetExpensesTotalAsync(DateTime from, DateTime to)
        {
            return await _expenseRepo.GetExpensesTotalAsync(from, to);
        }

        public async Task<decimal> GetCostOfGoodsSoldAsync(DateTime from, DateTime to)
        {
            return await _orderRepo.GetCostOfGoodsSoldAsync(from, to);
        }

        public async Task<decimal> GetProfitAsync(DateTime from, DateTime to)
        {
            var summary = await GetSummaryAsync(from, to);
            return summary.Profit;
        }

        public async Task<FinanceSummary> GetSummaryAsync(DateTime from, DateTime to)
        {
            var sales = await _orderRepo.GetSalesTotalAsync(from, to);
            var expenses = await _expenseRepo.GetExpensesTotalAsync(from, to);
            var cogs = await _orderRepo.GetCostOfGoodsSoldAsync(from, to);

            return new FinanceSummary
            {
                Sales           = sales,
                Expenses        = expenses,
                CostOfGoodsSold = cogs,
                Profit          = sales - cogs - expenses
            };
        }

        public async Task<int> GetOrderCountByDateAsync(DateTime date)
        {
            return await _orderRepo.GetOrderCountByDateAsync(date);
        }

        public async Task<int> GetLowStockCountAsync(int threshold = 10)
        {
            return await _productRepo.GetLowStockCountAsync(threshold);
        }

        public async Task<int> GetTotalCustomersAsync()
        {
            return await _customerRepo.GetTotalCustomersAsync();
        }
    }
}
