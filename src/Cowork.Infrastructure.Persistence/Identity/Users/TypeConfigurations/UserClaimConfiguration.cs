using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Infrastructure.Persistence.Identity.Users.TypeConfigurations;

public class UserClaimConfiguration : IEntityTypeConfiguration<UserClaim>
{
    private const string TableName = "UserClaims";

    public void Configure(EntityTypeBuilder<UserClaim> builder)
    {
        builder.ToTable(TableName, Schemas.Identity);

        builder.HasOne(userClaim => userClaim.User)
            .WithMany(user => user.Claims)
            .HasForeignKey(userClaim => userClaim.UserId);

        builder.HasQueryFilter(x => !x.User.IsDeleted);
    }
}