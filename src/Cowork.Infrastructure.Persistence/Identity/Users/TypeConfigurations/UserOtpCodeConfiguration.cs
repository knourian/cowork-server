using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Identity.Entities.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoWork.Infrastructure.Persistence.Identity.Users.TypeConfigurations;
public class UserOtpCodeConfiguration : IEntityTypeConfiguration<UserOtpCode>
{
    private const string TableName = "UserOtpCode";

    public void Configure(EntityTypeBuilder<UserOtpCode> builder)
    {
        builder.ToTable(TableName, Schemas.Identity);

        builder.HasKey(x => x.Id);
        builder.Property(x => x.UserId).IsRequired(false);

        builder.Property(x => x.Code).HasMaxLength(6);
        builder.Property(x => x.Recipient).HasMaxLength(50);

        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.ValidUntil).IsRequired();
        builder.Property(x => x.IsConfirmed).IsRequired().HasDefaultValue(false);

        builder.HasOne(x => x.User)
            .WithMany(x => x.UserOtpCodes)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

    }
}
