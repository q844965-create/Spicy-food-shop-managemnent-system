using System;

namespace nawab_sweets.Model_classes
{
    internal class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public Payment() {}

        public Payment(int paymentId, int orderId, decimal paymentAmount, DateTime paymentDate, PaymentMethod paymentMethod)
        {
            PaymentId = paymentId;
            OrderId = orderId;
            PaymentAmount = paymentAmount;
            PaymentDate = paymentDate;
            PaymentMethod = paymentMethod;
        }
    }
    public enum PaymentMethod
    {
        Cash,
        Card,
        Online
    }
}
