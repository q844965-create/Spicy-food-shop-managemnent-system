using System;

namespace nawab_sweets.Model_classes
{
    internal class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPriceAtSale { get; set; }  
        public OrderItem() {}

        public OrderItem(int orderItemId, int orderId, int productId, int quantity, decimal unitPriceAtSale)
        {
            OrderItemId = orderItemId;
            OrderId = orderId;
            ProductId = productId;
            Quantity = quantity;
            UnitPriceAtSale = unitPriceAtSale;
        }
    }
}
