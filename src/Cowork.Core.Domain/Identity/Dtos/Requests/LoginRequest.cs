namespace CoWork.Core.Domain.Identity.Dtos.Requests;

public record LoginRequest(string UserName, string Password);