using InnoCode.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnoCode.Models.Configurations
{
    public class NewConfiguration : _BaseConfiguration<New>
    {
        public override void Configure(EntityTypeBuilder<New> builder)
        {
            base.Configure(builder);
            builder.ToTable("News");
            builder.Property(e => e.Title).HasMaxLength(100).IsRequired();
            builder.Property(e => e.ShortDescription).HasMaxLength(400).IsRequired();
            builder.Property(e => e.Description).HasMaxLength(10000).IsRequired();
            builder.Property(e => e.ImgUrl).HasMaxLength(200).IsRequired();
        }
    }
}
