namespace EF_Home_Work_Eight.entities
{
    public class Order : BaseEntity
    {
        public string Number { get; set; }
        public DateTime Date { get; set; }
        public virtual List<Product>? Products { get; set; }
    }
}
