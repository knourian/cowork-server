using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Identity.Entities.Roles;

namespace CoWork.Infrastructure.Persistence.Identity.Roles.TypeConfigurations;

public class RoleClaimConfiguration : IEntityTypeConfiguration<RoleClaim>
{
    private const string TableName = "RoleClaims";

    public void Configure(EntityTypeBuilder<RoleClaim> builder)
    {
        builder.ToTable(TableName, Schemas.Identity);

        builder.HasOne(roleClaim => roleClaim.Role)
            .WithMany(role => role.Claims)
            .HasForeignKey(roleClaim => roleClaim.RoleId);
    }
}