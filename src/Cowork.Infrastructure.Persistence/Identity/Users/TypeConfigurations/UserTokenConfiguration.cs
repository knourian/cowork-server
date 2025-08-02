using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Infrastructure.Persistence.Identity.Users.TypeConfigurations;

public class UserTokenConfiguration : IEntityTypeConfiguration<UserToken>
{
    private const string TableName = "UserTokens";

    public void Configure(EntityTypeBuilder<UserToken> builder)
    {
        builder.ToTable(TableName, Schemas.Identity);
        builder.HasKey(x => x.Id);

        builder.HasOne(userToken => userToken.User)
            .WithMany(user => user.UserTokens)
            .HasForeignKey(userToken => userToken.UserId);

        builder.HasQueryFilter(x => !x.User.IsDeleted);

        builder.Property(ut => ut.AccessTokenHash).HasMaxLength(450);
        builder.Property(ut => ut.RefreshTokenIdHash).HasMaxLength(450).IsRequired();
        builder.Property(ut => ut.RefreshTokenIdHashSource).HasMaxLength(450);
    }
}