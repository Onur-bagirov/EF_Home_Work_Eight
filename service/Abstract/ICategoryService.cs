using EF_Home_Work_Eight.entities;

namespace EF_Home_Work_Eight.service.Abstract
{
    interface ICategoryService
    {
        public void Add(Category category);
        public List<Category> GetAll();
        public Category? GetById(int id);
        public void Update(int id, Category category);
        public void Remove(int id);
    }
}