namespace EF_Home_Work_Eight.entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public virtual List<Product>? Products { get; set; }
    }
}