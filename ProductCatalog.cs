using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*Add Product: Accepts details from the console and adds them to the list. Validate that the Price and StockQuantity cannot be negative.


View All Products: Display all available products retrieved from the collection.

Search Product by ID: Prompt for an ID. If not found, throw and catch your ProductNotFoundException.


Filter by Category (LINQ): Show products matching a user-specified category.


Low Stock Report (LINQ): Instantly pull up items requiring restocking.


Save & Exit: Commit records to the text file and terminate safely.*/
namespace ECommProdCatalogMgmtSys
{
    public class ProductCatalog
    {
        public List<Product> Products { get; set; }

        public const string filePath = "products.txt";

        public ProductCatalog()
        {
            Products = new List<Product>();
        }
        public void AddProduct(Product product)
        {
            Products.Add(product);
        }

        public Product SearchProduct(int id) 
        { 
            Product product = Products.Find(p => p.ProductId == id);

            if (product == null)
            {
                throw new ProductNotFoundException($"Product with ID {id} not found.");
            }
            return product;
        }

        public List<Product> ViewAllProducts()
        {
            return Products;
        }

        public List<Product> FilterByCategory(string category) 
        { 
            return Products.Where(p=> p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Product> LowStockReport(int thresholdQuantity)
        {
            return Products.Where(p=> p.StockQuantity < thresholdQuantity).ToList();
        }
        public void SaveToFile()
        {
            List<string> product = new List<string>();

            foreach (var p in Products)
            {
                product.Add($"{p.ProductId},{p.ProductName},{p.Category},{p.Price},{p.StockQuantity}");
            }

            File.WriteAllLines(filePath, product);
        }
        public void LoadFromFile()
        {
            if (!File.Exists(filePath)) 
            { 
                Console.WriteLine("No existing catalog file found. Startign with an empty catalog");
                return;
            }
            Products.Clear();
            string[] loadedProducts = File.ReadAllLines(filePath);

            foreach (var item in loadedProducts)
            {
                string[] product = item.Split(',');
                
                Product productObj = new Product()
                {
                    ProductId = int.Parse(product[0]),
                    ProductName = product[1],
                    Category = product[2],
                    Price = float.Parse(product[3]),
                    StockQuantity = int.Parse(product[4])
                };

                Products.Add(productObj);
            }

        }
    }
}
