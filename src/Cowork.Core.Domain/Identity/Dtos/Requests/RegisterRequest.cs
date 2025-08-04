using Microsoft.AspNetCore.Http;

namespace CoWork.Core.Domain.Identity.Dtos.Requests;
public record RegisterRequest
{
    public string Mobile { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public string NationalCode { get; set; }
    public DateTime DateOfBirth { get; set; }
    public IFormFile File { get; set; }
}
