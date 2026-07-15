using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories.Interfaces
{
    internal interface IPaymentRepository
    {
      
            Task<Payment> GetByOrderIdAsync(int orderId);
            Task<int> AddAsync(Payment payment);
            Task<decimal> GetPaidAmountForOrderAsync(int orderId);
    }
}
