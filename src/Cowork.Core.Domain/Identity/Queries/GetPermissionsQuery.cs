using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.Identity.Queries;
public record GetPermissionsQuery : ICachedQuery<Response<IList<MvcControllerDto>>>
{
    public string CacheKey => nameof(GetPermissionsQuery);

    public TimeSpan? Expiration => TimeSpan.FromMinutes(10);
}
