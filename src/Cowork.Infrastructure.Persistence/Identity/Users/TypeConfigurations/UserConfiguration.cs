using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Identity.Entities.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoWork.Infrastructure.Persistence.Identity.Users.TypeConfigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    private const string TableName = "Users";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(TableName, Schemas.Identity);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FirstName).HasMaxLength(450);
        builder.Property(x => x.LastName).HasMaxLength(450);
        builder.Property(x => x.SerialNumber).HasMaxLength(450);

        builder.Property(x => x.DateOfBirth).IsRequired(false);
        builder.Property(x => x.NationalCode).HasMaxLength(12).IsRequired(true);

        builder.Property(x => x.AvatarUrl).HasMaxLength(150).IsRequired(false);
        builder.Property(x => x.NationalCardUrl).HasMaxLength(150).IsRequired(false);

        builder.Ignore(x => x.DisplayName);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}