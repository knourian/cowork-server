using CoWork.Core.Domain.Base;
using CoWork.Core.Domain.MeetingRooms.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoWork.Infrastructure.Persistence.MeetingRooms.TypeConfigurations;
public class RoomBookingConfiguration : IEntityTypeConfiguration<RoomBooking>
{
    private const string TableName = "RoomBookings";
    public void Configure(EntityTypeBuilder<RoomBooking> builder)
    {
        builder.ToTable(TableName, Schemas.CoWork);

        builder.HasKey(x => x.Id);
        builder.Property(x => x.PersianDate).IsRequired().HasMaxLength(10);
        builder.Property(x => x.GeorgianDate).IsRequired();
        builder.Property(x => x.StartTime).IsRequired();
        builder.Property(x => x.EndTime).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.BasePricePerHourAtBooking)
            .IsRequired()
            .HasColumnType("decimal(12,0)");

        builder.Property(x => x.ReservedAllowanceMinutes).IsRequired();
        builder.Property(x => x.BillableMinutes).IsRequired();
        builder.Property(x => x.TotalAmountRial)
            .IsRequired()
            .HasColumnType("decimal(12,0)");

        builder.HasOne(x => x.Room)
            .WithMany()
            .HasForeignKey(x => x.RoomId);

        builder.HasOne(x => x.OwnerUser)
            .WithMany(x => x.RoomBookings)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}