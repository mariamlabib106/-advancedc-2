using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp14
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Category { get; set; } = default!; // "Electronics", "Clothing", "Food", "Books"
        public double Price { get; set; }
        public int Stock { get; set; }
    }

    public class ProductRepository
    {
      public static  List<Product> catalog = new()
{
    new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
    new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
    new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
    new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
    new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
    new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
    new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
    new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
    new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
    new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
};

        #region task1
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
        #endregion
        #region task1.3
        public static void PrintReport(List<Product> products, Action<Product> printer)
        {
            foreach (var product in products)
            {
                printer(product);
            }
        }
        #endregion
        #region task2.3
       
       public static List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transformer)
        {
            List<T> result = new();
            foreach (var product in products)
            {
                result.Add(transformer(product));
            }
            return result;
        }
        #endregion
        #region task3.3
        
       public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new();
            foreach (var product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
        #endregion

    }


    public class Program
    {
        static void Main(string[] args)
        {


            #region task1
             
            var electronics = ProductRepository.SearchProducts(ProductRepository.catalog, p => p.Category == "Electronics");
            Console.WriteLine("Electronics Products:");
            electronics.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} - Stock: {p.Stock}"));
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();


            var cheapProducts = ProductRepository.SearchProducts(ProductRepository.catalog, p => p.Price < 50);
            Console.WriteLine("Products cheaper than $50:");
            cheapProducts.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} - Stock: {p.Stock}"));
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            var inStock = ProductRepository.SearchProducts(ProductRepository.catalog, p => p.Stock > 0);
            Console.WriteLine("Products in stock:");
            inStock.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} - Stock: {p.Stock}"));

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            var clothingUnder100 = ProductRepository.SearchProducts(ProductRepository.catalog, p => p.Category == "Clothing" && p.Price < 100);
            Console.WriteLine("Clothing products under $100:");
            clothingUnder100.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} - Stock: {p.Stock}"));
            #endregion
            #region task1.3 
            Console.WriteLine("=== Short Report ===");
            ProductRepository. PrintReport(ProductRepository.catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("\n=== Detailed Report ===");
            ProductRepository. PrintReport(ProductRepository.catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            #endregion
            #region task2.3
            Console.WriteLine("\n=== Summary List ===");
            var summaryList = ProductRepository.TransformProducts(ProductRepository.catalog, p => $"{p.Name} (${p.Price})");
            summaryList.ForEach(Console.WriteLine);

            Console.WriteLine("\n=== Price Label ===");
            var priceLabels = ProductRepository.TransformProducts(ProductRepository.catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
            for (int i = 0; i < ProductRepository.catalog.Count; i++)
            {
                Console.WriteLine($"{ProductRepository.catalog[i].Name}: {priceLabels[i]}");
            }
            #endregion
            #region task3.3
            Console.WriteLine("\n=== Low-Stock Alert ===");
            var lowStock = ProductRepository. FilterProducts(ProductRepository.catalog, p => p.Stock < 20);
            lowStock.ForEach(p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));
        }
    }
}
            #endregion
        