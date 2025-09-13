using EF_Home_Work_Eight.context;
using EF_Home_Work_Eight.entities;
using EF_Home_Work_Eight.service.Abstract;
using Microsoft.EntityFrameworkCore;
namespace EF_Home_Work_Eight.service
{
    public class ProductService : IProductService
    {
        ShopDataBase Db;
        public ProductService(ShopDataBase db)
        {
            Db = db;
        }
        public void Add(Product product)
        {
            Db.Products.Add(product);
            Db.SaveChanges();
        }
        public List<Product> GetAll()
        {
            return Db.Products.Include(x => x.Categories).ToList();
        }

        public Product? GetById(int id)
        {
            return Db.Products.Include(x => x.Categories).FirstOrDefault(x => x.ID == id);
        }
        public void Update(int id, Product product)
        {
            var exist = Db.Products.Find(id);
            if (exist != null)
            {
                exist.Name = product.Name;
                exist.Price = product.Price;
                exist.CategoryId = product.CategoryId;
                Db.SaveChanges();
            }
        }
        public void Remove(int id)
        {
            var product = Db.Products.Find(id);
            if (product != null)
            {
                Db.Products.Remove(product);
                Db.SaveChanges();
            }
        }
    }
}
