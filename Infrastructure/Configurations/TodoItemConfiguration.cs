using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    public class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
    {
        public void Configure(EntityTypeBuilder<TodoItem> builder)
        {
            builder.Property(ti => ti.Title)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(ti => ti.Description)
                .HasMaxLength(300);

            //builder.HasQueryFilter(ti => ti.IsDeleted == false);

            //builder.HasIndex(ti => ti.IsDeleted).HasFilter("is_deleted=0");
        }
    }
}
