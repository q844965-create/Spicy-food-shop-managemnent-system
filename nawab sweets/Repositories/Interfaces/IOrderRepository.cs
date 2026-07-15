using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories.Interfaces
{
    internal interface IOrderRepository
    {
    
            Task<Order> GetByIdAsync(int orderId);
            Task<List<OrderItem>> GetItemsForOrderAsync(int orderId);
            Task<int> AddAsync(Order order);
            Task AddItemAsync(OrderItem item);
            Task UpdateStatusAsync(int orderId, OrderStatus status);
            Task<decimal> GetSalesTotalAsync(DateTime from, DateTime to);
            Task<decimal> GetCostOfGoodsSoldAsync(DateTime from, DateTime to);
            Task<int> GetOrderCountByDateAsync(DateTime date);
            Task<List<Order>> GetUnpaidOrdersForCustomerAsync(int customerId);
            Task<decimal> GetRemainingBalanceAsync(int orderId);
            Task<decimal> GetTotalOutstandingAsync();
            Task<List<OrderSummary>> GetAllOrderSummariesAsync();
        }
    }

