using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.Identity.Entities.Roles;

namespace CoWork.Infrastructure.Persistence.Identity.Roles.TypeConfigurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    private const string TableName = "Roles";

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable(TableName, Schemas.Identity);

        builder.Property(x => x.Description).HasMaxLength(400);
    }
}