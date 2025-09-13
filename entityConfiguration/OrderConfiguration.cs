using EF_Home_Work_Eight.entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace EF_Home_Work_Eight.EntityConfiguration
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(o => o.ID);
            builder.Property(o => o.Number).IsRequired().HasMaxLength(50);
            builder.Property(o => o.Date).IsRequired();
            builder.HasMany(o => o.Products).WithMany(p => p.Orders).UsingEntity(j => j.ToTable("OrderProducts"));
        }
    }
}