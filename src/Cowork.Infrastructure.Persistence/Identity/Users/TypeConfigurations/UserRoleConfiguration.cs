using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Infrastructure.Persistence.Identity.Users.TypeConfigurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    private const string TableName = "UserRoles";

    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable(TableName, Schemas.Identity);

        builder.HasOne(userRole => userRole.Role)
            .WithMany(role => role.Users)
            .HasForeignKey(userRole => userRole.RoleId);

        builder.HasOne(userRole => userRole.User)
            .WithMany(user => user.Roles)
            .HasForeignKey(userRole => userRole.UserId);

        builder.HasQueryFilter(x => !x.User.IsDeleted);
    }
}