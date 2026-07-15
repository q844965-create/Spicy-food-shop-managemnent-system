using nawab_sweets.Repositories;
using nawab_sweets.Repositories.Interfaces;
using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace nawab_sweets.Services
{
    public class CreditService
    {
        private readonly ICustomerRepository _customerRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly IPaymentRepository _paymentRepo;

        public CreditService()
        {
            _customerRepo = new CustomerRepository();
            _orderRepo = new OrderRepository();
            _paymentRepo = new PaymentRepository();
        }

        public async Task<List<CustomerCredit>> GetOutstandingByCustomerAsync()
        {
            return await _customerRepo.GetOutstandingCreditsAsync();
        }

        public async Task<List<Order>> GetUnpaidOrdersForCustomerAsync(int customerId)
        {
            return await _orderRepo.GetUnpaidOrdersForCustomerAsync(customerId);
        }

        public async Task<decimal> GetPaidAmountForOrderAsync(int orderId)
        {
            return await _paymentRepo.GetPaidAmountForOrderAsync(orderId);
        }

        public async Task RecordPaymentAsync(int orderId, decimal amount, PaymentMethod method)
        {
            if (amount <= 0)
                throw new ArgumentException("Payment amount must be greater than zero.");

            decimal remaining = await _orderRepo.GetRemainingBalanceAsync(orderId);

            if (amount > remaining)
                throw new InvalidOperationException(
                    $"Payment of {amount:C} exceeds the remaining balance of {remaining:C}.");

            var payment = new Payment
            {
                OrderId = orderId,
                PaymentAmount = amount,
                PaymentMethod = method,
                PaymentDate = DateTime.Now
            };

            await _paymentRepo.AddAsync(payment);
        }

        public async Task<decimal> GetTotalOutstandingAsync()
        {
            return await _orderRepo.GetTotalOutstandingAsync();
        }
    }
}
