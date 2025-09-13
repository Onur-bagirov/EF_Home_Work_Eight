using EF_Home_Work_Eight.context;
using EF_Home_Work_Eight.entities;
using EF_Home_Work_Eight.service.Abstract;
using Microsoft.EntityFrameworkCore;
namespace EF_Home_Work_Eight.service
{
    public class CategoryService : ICategoryService
    {
        ShopDataBase Db;
        public CategoryService(ShopDataBase db)
        {
            Db = db;
        }
        public void Add(Category category)
        {
            Db.Categories.Add(category);
            Db.SaveChanges();
        }
        public List<Category> GetAll()
        {
            return Db.Categories.Include(x => x.Products).ToList();
        }
        public Category? GetById(int id)
        {
            return Db.Categories.Include(c => c.Products)
                                .FirstOrDefault(x => x.ID == id);
        }
        public void Update(int id, Category category)
        {
            var exist = Db.Categories.Find(id);
            if (exist != null)
            {
                exist.Name = category.Name;
                Db.SaveChanges();
            }
        }
        public void Remove(int id)
        {
            var category = Db.Categories.Find(id);
            if (category != null)
            {
                Db.Categories.Remove(category);
                Db.SaveChanges();
            }
        }
    }
}