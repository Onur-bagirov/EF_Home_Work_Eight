using EF_Home_Work_Eight.context;
using EF_Home_Work_Eight.entities;
using EF_Home_Work_Eight.service.Abstract;
using Microsoft.EntityFrameworkCore;
namespace EF_Home_Work_Eight.service
{
    public class OrderService : IOrderService
    {
        ShopDataBase Db;
        public OrderService(ShopDataBase db)
        {
            Db = db;
        }
        public void Add(Order order)
        {
            Db.Orders.Add(order);
            Db.SaveChanges();
        }
        public List<Order> GetAll()
        {
            return Db.Orders.Include(x => x.Products).ToList();
        }
        public Order? GetById(int id)
        {
            return Db.Orders.Include(x => x.Products).FirstOrDefault(x => x.ID == id);
        }
        public void Update(int id, Order order)
        {
            var exist = Db.Orders.Find(id);
            if (exist != null)
            {
                exist.Number = order.Number;
                exist.Date = order.Date;
                exist.Products = order.Products;
                Db.SaveChanges();
            }
        }
        public void Remove(int id)
        {
            var order = Db.Orders.Find(id);
            if (order != null)
            {
                Db.Orders.Remove(order);
                Db.SaveChanges();
            }
        }
    }
}
