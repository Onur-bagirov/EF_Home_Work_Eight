using EF_Home_Work_Eight.entities;

namespace EF_Home_Work_Eight.service.Abstract
{
    internal interface IProductService
    {
        public void Add(Product product);
        public List<Product> GetAll();
        public Product? GetById(int id);
        public void Update(int id, Product product);
        public void Remove(int id);
    }
}
