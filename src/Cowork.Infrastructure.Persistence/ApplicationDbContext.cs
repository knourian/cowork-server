using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Core.Domain.MeetingRooms.Entities;
using CoWork.Infrastructure.Persistence.Extensions;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoWork.Infrastructure.Persistence;

public class
    ApplicationDbContext : IdentityDbContext<User, Role, long, UserClaim, UserRole, UserLogin, RoleClaim, UserToken>
{
    #region 
    // Add Db Set
    public DbSet<MeetingRoom> MeetingRooms { get; set; } = null!;
    public DbSet<RoomImage> RoomImages { get; set; } = null!;
    public DbSet<RoomAttrKey> RoomAttrKeys { get; set; } = null!;
    public DbSet<RoomAttrValue> RoomAttrValues { get; set; } = null!;


    #endregion


    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.AddCustomMappings();
    }
}