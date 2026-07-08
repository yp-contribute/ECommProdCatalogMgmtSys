using ECommProdCatalogMgmtSys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//eate a class named Product with the following auto-implemented properties:

//ProductId(int)

//ProductName(string)

//Category(string)

//Price(double)

//StockQuantity(int)

//Implement a parameterized constructor to initialize these fields.

//Override the ToString() method to display product details cleanly.

namespace ECommProdCatalogMgmtSys
{

    public class Product
    {
        public int ProductId { get; set; }

        public string? ProductName { get; set; }

        public string? Category { get; set; }

        public float Price { get; set; }

        public int StockQuantity { get; set; }

        public Product()
        {
            ProductId = 0;
            ProductName = string.Empty;
            Category = string.Empty;
            Price = 0.0f;
            StockQuantity = 0;
        }
        public Product(int productId, string productName, string category, float price, int stockQuantity)
        {
            ProductId = productId;
            ProductName = productName;
            Category = category;
            Price = price;
            StockQuantity = stockQuantity;
        }

        public override string ToString()
        {
            return $"ProductId: {ProductId}, ProductName: {ProductName}, Category: {Category}, Price: {Price}, StockQuantity: {StockQuantity}";
        }
    }
}
