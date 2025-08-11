using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.MeetingRooms.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoWork.Infrastructure.Persistence.MeetingRooms.TypeConfigurations;
public class RoomAttrKeyConfiguration : IEntityTypeConfiguration<RoomAttrKey>
{
    private const string TableName = "RoomAttrKeys";
    public void Configure(EntityTypeBuilder<RoomAttrKey> builder)
    {
        builder.ToTable(TableName, Schemas.CoWork);

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Description).HasMaxLength(256);
    }
}
