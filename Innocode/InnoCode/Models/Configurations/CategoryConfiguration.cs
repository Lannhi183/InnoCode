using InnoCode.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnoCode.Models.Configurations
{
    public class CategoryConfiguration : _BaseConfiguration<Category>
    {
        public override void Configure(EntityTypeBuilder<Category> builder)
        {
            base.Configure(builder);
            builder.ToTable("Categories");
            builder.Property(e => e.CategoryName).HasMaxLength(50).IsRequired();
        }
    }
}
