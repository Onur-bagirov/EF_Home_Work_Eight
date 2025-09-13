namespace EF_Home_Work_Eight.entities
{
    public class BaseEntity
    {
        public int ID { get; set; }
        public DateTime Create { get; set; } = DateTime.Now;
        public DateTime Update { get; set; }
        public DateTime Delete { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
