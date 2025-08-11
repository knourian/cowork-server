using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.MeetingRooms.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoWork.Infrastructure.Persistence.MeetingRooms.TypeConfigurations;
public class UserMonthlyAllowanceConfiguration : IEntityTypeConfiguration<UserMonthlyAllowance>
{
    private const string TableName = "UserMonthlyAllowances";
    public void Configure(EntityTypeBuilder<UserMonthlyAllowance> builder)
    {
        builder.ToTable(TableName, Schemas.CoWork);

        builder.HasKey(x => new { x.UserId, x.Year, x.Month });
        builder.Property(x => x.UsedMinutes).IsRequired();
        builder.Property(x => x.RemainingMinutes).IsRequired();
    }
}
