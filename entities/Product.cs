namespace EF_Home_Work_Eight.entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public virtual Category? Categories { get; set; }
        public virtual List<Order>? Orders { get; set; }
    }
}
