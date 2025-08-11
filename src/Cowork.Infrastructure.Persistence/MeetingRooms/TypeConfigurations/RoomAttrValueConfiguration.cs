using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.MeetingRooms.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoWork.Infrastructure.Persistence.MeetingRooms.TypeConfigurations;
public class RoomAttrValueConfiguration : IEntityTypeConfiguration<RoomAttrValue>
{
    private const string TableName = "RoomAttrValues";
    public void Configure(EntityTypeBuilder<RoomAttrValue> builder)
    {
        builder.ToTable(TableName, Schemas.CoWork);

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Value).IsRequired().HasMaxLength(128);
        builder.HasOne(x => x.Room)
            .WithMany(x => x.Attributes)
            .HasForeignKey(x => x.RoomId);
        builder.HasOne(x => x.AttrKey)
            .WithMany()
            .HasForeignKey(x => x.AttrKeyId);
    }
}