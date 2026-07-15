using System;

namespace nawab_sweets.Model_classes
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal FinalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public Order() {}

        public Order(int orderId, int customerId, decimal totalAmount, decimal totalDiscount, decimal finalAmount, DateTime orderDate, OrderStatus orderStatus)
        {
            OrderId = orderId;
            CustomerId = customerId;
            TotalAmount = totalAmount;
            TotalDiscount = totalDiscount;
            FinalAmount = finalAmount;
            OrderDate = orderDate;
            OrderStatus = orderStatus;
        }
    }
    public enum OrderStatus
    {
        Pending,
        Shipped,
        Delivered,
        Paid,
        Cancelled
    }
}
