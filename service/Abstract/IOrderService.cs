using EF_Home_Work_Eight.entities;

namespace EF_Home_Work_Eight.service.Abstract
{
    interface IOrderService
    {
        public void Add(Order order);
        public List<Order> GetAll();
        public Order? GetById(int id);
        public void Update(int id, Order order);
        public void Remove(int id);
    }
}