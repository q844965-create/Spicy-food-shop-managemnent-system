namespace nawab_sweets.Model_classes
{
    public class OrderSummary
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public decimal FinalAmount { get; set; }
        public System.DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }
    }
}
