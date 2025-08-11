using CoWork.Core.Domain.Common.Models.Settings;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Core.Domain.MeetingRooms.Entities;
using CoWork.Framework.AspNetCore.DependencyInjection;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CoWork.Infrastructure.Persistence.Identity;

public class IdentityDbInitializer : IIdentityDbInitializer, IScopedLifetime
{
    private readonly IOptionsSnapshot<SiteSetting> _adminUserSeedOptions;
    private readonly IApplicationUserManager _applicationUserManager;
    private readonly ILogger<IdentityDbInitializer> _logger;
    private readonly IApplicationRoleManager _roleManager;
    private readonly IServiceScopeFactory _scopeFactory;

    public IdentityDbInitializer(
        IApplicationUserManager applicationUserManager,
        IServiceScopeFactory scopeFactory,
        IApplicationRoleManager roleManager,
        IOptionsSnapshot<SiteSetting> adminUserSeedOptions,
        ILogger<IdentityDbInitializer> logger
    )
    {
        ArgumentNullException.ThrowIfNull(applicationUserManager);
        _applicationUserManager = applicationUserManager;

        ArgumentNullException.ThrowIfNull(scopeFactory);
        _scopeFactory = scopeFactory;

        ArgumentNullException.ThrowIfNull(roleManager);
        _roleManager = roleManager;

        ArgumentNullException.ThrowIfNull(adminUserSeedOptions);
        _adminUserSeedOptions = adminUserSeedOptions;

        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <summary>
    ///     Applies any pending migrations for the context to the database.
    ///     Will create the database if it does not already exist.
    /// </summary>
    public void Initialize()
    {
        _scopeFactory.RunScopedService<ApplicationDbContext>(context => { context.Database.Migrate(); });
    }

    /// <summary>
    ///     Adds some default values to the IdentityDb
    /// </summary>
    public void SeedData()
    {
        if (_adminUserSeedOptions.Value.AdminUserSeed.NeedSeed)
        {

            _scopeFactory.RunScopedService<IIdentityDbInitializer>(identityDbSeedData =>
            {
                var result = identityDbSeedData.SeedDatabaseWithAdminUserAsync().GetAwaiter().GetResult();
                if (result == IdentityResult.Failed())
                {
                    throw new InvalidOperationException(result.DumpErrors());
                }
            });

            _scopeFactory.RunScopedService<ApplicationDbContext>(context =>
            {
                if (!context.Roles.Any())
                {
                    context.Roles.Add(new Role(ConstantRoles.Admin));
                    context.Roles.Add(new Role(ConstantRoles.User));
                    context.SaveChanges();
                }
            });
        }

        _scopeFactory.RunScopedService<ApplicationDbContext>(context =>
        {
            if (!context.RoomAttrKeys.Any())
            {
                var projectorKey = new RoomAttrKey { Key = "Projector", Description = "Has Projector" };
                var whiteboardKey = new RoomAttrKey { Key = "Whiteboard", Description = "Has Whiteboard" };
                var capacityKey = new RoomAttrKey { Key = "Capacity", Description = "Room Capacity" };
                context.RoomAttrKeys.AddRange(projectorKey, whiteboardKey, capacityKey);
                context.SaveChanges();
            }


            if (!context.MeetingRooms.Any())
            {
                var room1 = new MeetingRoom
                {
                    Name = "اتاق جلسه یک",
                    Description = "",
                    IsActive = true,
                    DailyStartTime = new TimeSpan(8, 0, 0),
                    DailyEndTime = new TimeSpan(23, 59, 0),
                    MaxBookingDurationMinutes = 120,
                    BasePricePerHour = 165_000m
                };
                var room2 = new MeetingRoom
                {
                    Name = "اتاق جلسه دو",
                    Description = "",
                    IsActive = true,
                    DailyStartTime = new TimeSpan(8, 0, 0),
                    DailyEndTime = new TimeSpan(23, 59, 0),
                    MaxBookingDurationMinutes = 120,
                    BasePricePerHour = 165_000m
                };
                var room3 = new MeetingRoom
                {
                    Name = "اتاق جلسه سه",
                    Description = "",
                    IsActive = true,
                    DailyStartTime = new TimeSpan(8, 0, 0),
                    DailyEndTime = new TimeSpan(23, 59, 0),
                    MaxBookingDurationMinutes = 120,
                    BasePricePerHour = 165_000m
                };
                context.MeetingRooms.AddRange(room1, room2, room3);
                context.SaveChanges();
            }


            if (!context.RoomAttrValues.Any())
            {
                var projectorKey = context.RoomAttrKeys.First(k => k.Key == "Projector");
                var whiteboardKey = context.RoomAttrKeys.First(k => k.Key == "Whiteboard");
                var capacityKey = context.RoomAttrKeys.First(k => k.Key == "Capacity");


                var allRooms = context.MeetingRooms.ToList();
                var attrValues = new List<RoomAttrValue>();

                foreach (var roomId in allRooms.Select(x => x.Id))
                {
                    attrValues.Add(new RoomAttrValue
                    {
                        RoomId = roomId,
                        AttrKeyId = projectorKey.Id,
                        Value = "پروژکتور"
                    });
                    attrValues.Add(new RoomAttrValue
                    {
                        RoomId = roomId,
                        AttrKeyId = whiteboardKey.Id,
                        Value = "وایت برد"
                    });
                    attrValues.Add(new RoomAttrValue
                    {
                        RoomId = roomId,
                        AttrKeyId = capacityKey.Id,
                        Value = "4 - 6"
                    });
                }

                context.RoomAttrValues.AddRange(attrValues);
                context.SaveChanges();
            }

            if (!context.RoomImages.Any())
            {
                var allRooms = context.MeetingRooms.ToList();
                var images = new List<RoomImage>();

                foreach (var room in allRooms.Select(x => x.Id))
                {
                    images.Add(new RoomImage
                    {
                        RoomId = room,
                        Url = "https://placehold.co/400x600/blue/white"
                    });
                    images.Add(new RoomImage
                    {
                        RoomId = room,
                        Url = "https://placehold.co/400x600/orange/white"
                    });
                    images.Add(new RoomImage
                    {
                        RoomId = room,
                        Url = "https://placehold.co/400x600/magenta/white"
                    });
                }

                context.RoomImages.AddRange(images);
                context.SaveChanges();
            }
        });


    }

    public async Task<IdentityResult> SeedDatabaseWithAdminUserAsync()
    {
        var adminUserSeed = _adminUserSeedOptions.Value.AdminUserSeed;
        ArgumentNullException.ThrowIfNull(adminUserSeed);

        var name = adminUserSeed.Username;
        var password = adminUserSeed.Password;
        var email = adminUserSeed.Email;
        var roleName = adminUserSeed.RoleName;

        var thisMethodName = nameof(SeedDatabaseWithAdminUserAsync);

        var adminUser = await _applicationUserManager.FindByNameAsync(name);
        if (adminUser != null)
        {
            _logger.LogInformation($"{thisMethodName}: adminUser already exists.");
            return IdentityResult.Success;
        }

        //Create the `Admin` Role if it does not exist
        var adminRole = await _roleManager.FindByNameAsync(roleName);
        if (adminRole == null)
        {
            adminRole = new Role(roleName);
            var adminRoleResult = await _roleManager.CreateAsync(adminRole);
            if (adminRoleResult == IdentityResult.Failed())
            {
                _logger.LogError(
                    $"{thisMethodName}: adminRole CreateAsync failed. {adminRoleResult.DumpErrors()}");
                return IdentityResult.Failed();
            }
        }
        else
        {
            _logger.LogInformation($"{thisMethodName}: adminRole already exists.");
        }

        adminUser = new User
        {
            UserName = name,
            Email = email,
            EmailConfirmed = true,
            LockoutEnabled = true,
            SerialNumber = Guid.NewGuid().ToString("N"),
            IsActive = true,
            NationalCode = "0111001110",
            DateOfBirth = new DateTime(1990, 05, 01, 0, 0, 0, DateTimeKind.Utc)
        };
        var adminUserResult = await _applicationUserManager.CreateAsync(adminUser, password);
        if (adminUserResult == IdentityResult.Failed())
        {
            _logger.LogError($"{thisMethodName}: adminUser CreateAsync failed. {adminUserResult.DumpErrors()}");
            return IdentityResult.Failed();
        }

        var setLockoutResult = await _applicationUserManager.SetLockoutEnabledAsync(adminUser, false);
        if (setLockoutResult == IdentityResult.Failed())
        {
            _logger.LogError(
                $"{thisMethodName}: adminUser SetLockoutEnabledAsync failed. {setLockoutResult.DumpErrors()}");
            return IdentityResult.Failed();
        }

        var addToRoleResult = await _applicationUserManager.AddToRoleAsync(adminUser, adminRole.Name);
        if (addToRoleResult == IdentityResult.Failed())
        {
            _logger.LogError(
                $"{thisMethodName}: adminUser AddToRoleAsync failed. {addToRoleResult.DumpErrors()}");
            return IdentityResult.Failed();
        }

        return IdentityResult.Success;
    }
}