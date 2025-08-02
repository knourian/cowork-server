using System.ComponentModel;

namespace CoWork.Framework.AspNetCore.Models;

public enum ErrorCode
{
    [Description("Bad request")] BadRequest = 400,

    [Description("Unauthorized access")] UnAuthorized = 401,

    [Description("Duplicate Record")] Duplicate = 409,

    [Description("Not found")] NotFound = 404,

    [Description("Validation error")] ValidationError = 422,

    [Description("Resource locked")] Locked = 423,

    [Description("Server error")] ServerError = 500,

    [Description("Database error")] DbError = 5001,
    [Description("Invalid state")] InvalidState = 5002,
}