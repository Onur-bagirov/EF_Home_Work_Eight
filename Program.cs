using EF_Home_Work_Eight.context;
using EF_Home_Work_Eight.entities;
using Microsoft.EntityFrameworkCore;

namespace EF_Home_Work_Eight
{
    public class Program
    {
        static void Main(string[] args)
        {
            ShopDataBase context = new ShopDataBase();

            var category1 = new Category() { Name = "Elektronika" };
            var category2 = new Category() { Name = "Mebel" };
            var category3 = new Category() { Name = "Neqliyyat" };

            var product1 = new Product() { Name = "Televizor", Price = 1500, Categories = category1 };
            var product2 = new Product() { Name = "Ayfon", Price = 2500, Categories = category1 };
            var product3 = new Product() { Name = "Blender", Price = 500, Categories = category1 };
            var product4 = new Product() { Name = "Kreslo", Price = 300, Categories = category2 };
            var product5 = new Product() { Name = "Skuter", Price = 1200, Categories = category3 };

            context.Categories.AddRange(category1, category2, category3);
            context.Products.AddRange(product1, product2, product3, product4, product5);

            context.SaveChanges();

            var categories = context.Categories.ToList();

            foreach (var c in categories)
            {
                Console.WriteLine($"{c.ID} - {c.Name} - {c.Name}");
            }

            var orders = context.Orders.Include(o => o.Products).ToList();

            foreach (var o in orders)
            {
                Console.WriteLine($"{o.ID} - {o.Number}");
                foreach (var p in o.Products)
                {
                    Console.WriteLine($"\t{p.ID} - {p.Name} - {p.Price}");
                }
            }

            var products = context.Products.Include(p => p.Categories).ToList();

            foreach (var p in products)
            {
                Console.WriteLine($"{p.ID} - {p.Name} - {p.Price} - {p.Categories?.Name}");
            }
        }
    }
}
