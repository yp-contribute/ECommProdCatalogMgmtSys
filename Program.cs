namespace ECommProdCatalogMgmtSys
{
    internal class Program
    {
        private static void printMenu()
        {
            Console.WriteLine(" E-COMMERCE PRODUCT CATALOG MANAGEMENT ");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View All Products");
            Console.WriteLine("3. Search Product by ID");
            Console.WriteLine("4. Filter Products by Category");
            Console.WriteLine("5. Generate Low Stock Report");
            Console.WriteLine("6. Exit");

            Console.WriteLine("Enter your choice");
        }   
        static void Main(string[] args)
        {
            ProductCatalog catalog = new ProductCatalog();

            catalog.LoadFromFile();

            bool running = true;

            while (running)
            {
                printMenu();
                string choice = Console.ReadLine();

                switch (choice) 
                {
                    case "1":
                        {
                            Product newProduct = AddProduct();
                            catalog.AddProduct(newProduct);
                            break;
                        }
                    case "2":
                        {
                            ViewAllProducts(catalog);
                            break;
                        }
                    case "3":
                        {
                            SearchProductById(catalog);
                            break;
                        }
                    case "4":
                        {
                            FilterByCategory(catalog);
                            break;
                        }
                    case "5":
                        {
                            LowStockReport(catalog);
                            break;
                        }
                    case "6":
                        {
                            catalog.SaveToFile();
                            running = false;
                            Console.WriteLine("Exiting application. Goodbye!");
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                        }
                }
            }

        }

        private static void LowStockReport(ProductCatalog catalog)
        {
            Console.WriteLine("Enter threshold quantity for low stock report:");
            int threshold = int.Parse(Console.ReadLine());
            List<Product> lowStockProducts = catalog.LowStockReport(threshold);
            foreach (var product in lowStockProducts)
            {
                Console.WriteLine(product);
            }
        }

        private static void FilterByCategory(ProductCatalog catalog)
        {
            Console.WriteLine("Enter Category to filter:");
            string category = Console.ReadLine();
            List<Product> filteredProducts = catalog.FilterByCategory(category);
            foreach (var product in filteredProducts)
            {
                Console.WriteLine(product);
            }
        }

        private static void SearchProductById(ProductCatalog catalog)
        {
            Console.WriteLine("Enter Product ID to search:");
            int id = int.Parse(Console.ReadLine());

            Product found = catalog.SearchProduct(id);
            Console.WriteLine(found);
        }

        private static void ViewAllProducts(ProductCatalog catalog)
        {
            List<Product> products = catalog.ViewAllProducts();
            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
        }

        private static Product AddProduct()
        {
            Console.WriteLine("Enter Product ID:");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Product Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Product Category:");
            string category = Console.ReadLine();
            Console.WriteLine("Enter Product Price:");
            float price = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter Product Quantity:");
            int quantity = int.Parse(Console.ReadLine());

            Product newProduct = new Product(id, name, category, price, quantity);
            return newProduct;
        }
    }
}
