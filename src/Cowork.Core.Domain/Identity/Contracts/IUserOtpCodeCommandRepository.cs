
using CoWork.Core.Domain.Base.Contracts;
using CoWork.Core.Domain.Identity.Entities.Users;

namespace CoWork.Core.Domain.Identity.Contracts;
public interface IUserOtpCodeCommandRepository : IBaseCommandRepository<UserOtpCode, long>
{
    Task<UserOtpCode> GetByRecipient(string mobile, string email);
}
