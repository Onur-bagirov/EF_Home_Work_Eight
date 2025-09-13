using EF_Home_Work_Eight.entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace EF_Home_Work_Eight.entityConfiguration
{
    internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(c => c.ID);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.HasMany(c => c.Products).WithOne(p => p.Categories).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
