using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.Configurations;

public class CommentConfigure : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(comm => comm.Id);
        builder.Property(comm => comm.Text)
        .HasMaxLength(500);
        builder.Property(comm => comm.CreatedAt)
      .HasDefaultValueSql("NOW()");
    }
}
