using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Contracts;
using CoWork.Core.Domain.Identity.Entities.Users;
using CoWork.Framework.AspNetCore.DependencyInjection;
using CoWork.Infrastructure.Persistence.Base.Repositories;

namespace CoWork.Infrastructure.Persistence.Identity.Users;
public class UserOtpCodeCommandRepository : BaseCommandRepository<UserOtpCode, long>, IUserOtpCodeCommandRepository, IScopedLifetime
{
    public UserOtpCodeCommandRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }
}
