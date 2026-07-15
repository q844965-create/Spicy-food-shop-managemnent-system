using System;

namespace nawab_sweets.Model_classes
{
    internal class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public decimal ProductPrice { get; set; }
        public decimal ProductCostPrice { get; set; }  
        public int ProductStock { get; set; }
        public string ProductCategory { get; set; }
        public string ProductImage { get; set; }
        public Product() {}

        public Product(int productId, string productName, string productDescription,
                       decimal productPrice, decimal productCostPrice, int productStock,
                       string productCategory, string productImage)
        {
            ProductId = productId;
            ProductName = productName;
            ProductDescription = productDescription;
            ProductPrice = productPrice;
            ProductCostPrice = productCostPrice;
            ProductStock = productStock;
            ProductCategory = productCategory;
            ProductImage = productImage;
        }
    }
}