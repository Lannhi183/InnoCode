using InnoCode.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnoCode.Models.Configurations
{
    public class SchoolConfiguration : _BaseConfiguration<SchoolInfo>
    {
        public override void Configure(EntityTypeBuilder<SchoolInfo> builder)
        {
            base.Configure(builder);
            builder.ToTable("SchoolInfoes");
            builder.Property(e => e.SchoolName).HasMaxLength(100).IsRequired();
            builder.Property(e => e.SchoolDescription)
                   .HasColumnType("TEXT")
                   .IsRequired();
        }
    }
}
