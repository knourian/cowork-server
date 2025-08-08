using CoWork.Core.Domain.Base.Entities;

namespace CoWork.Core.Domain.Identity.Entities.Users;
public class UserOtpCode : BaseEntity<long>
{
    public UserOtpCode(string recipient, string code) : this()
    {
        Recipient = recipient;
        Code = code;
    }

    private UserOtpCode()
    {
        CreatedAt = DateTime.UtcNow;
        ValidUntil = CreatedAt.AddMinutes(2);
    }
    public long? UserId { get; set; }
    public string Recipient { get; set; }
    public string Code { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ValidUntil { get; set; }
    public bool IsConfirmed { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public virtual User User { get; set; }
    public bool IsExpired => DateTime.UtcNow > ValidUntil;

    public void Confirmed()
    {
        IsConfirmed = true;
        ConfirmedAt = DateTime.UtcNow;
    }
}
