using System;

namespace nawab_sweets.Model_classes
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerAddress { get; set; }


        public Customer() {}

        public Customer(int customerId, string customerName, string customerPhone, string customerEmail, string customerAddress)
        {
            CustomerId = customerId;
            CustomerName = customerName;
            CustomerPhone = customerPhone;
            CustomerEmail = customerEmail;
            CustomerAddress = customerAddress;
        }
    }

    public class CustomerCredit
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalOwed { get; set; }
    }
}