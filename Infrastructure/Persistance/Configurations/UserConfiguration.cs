using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(user => user.Id);

        builder.Property(user => user.UserName)
        .IsRequired()
        .HasMaxLength(40);
        builder.HasIndex(user => user.UserName)
        .IsUnique();

        builder.Property(user => user.Email)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(user => user.Email)
        .IsUnique();

        builder.Property(user => user.Bio)
        .HasMaxLength(500);
    }
}
