using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Infrastructure.Persistence.Identity.Users.TypeConfigurations;

public class UserLoginConfiguration : IEntityTypeConfiguration<UserLogin>
{
    private const string TableName = "UserLogin";

    public void Configure(EntityTypeBuilder<UserLogin> builder)
    {
        builder.ToTable(TableName, Schemas.Identity);

        builder.HasOne(userLogin => userLogin.User)
            .WithMany(user => user.Logins)
            .HasForeignKey(userLogin => userLogin.UserId);

        builder.HasQueryFilter(x => !x.User.IsDeleted);
    }
}