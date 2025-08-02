using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Identity.Dtos;
using CoWork.Core.Domain.Identity.Dtos.Requests;
using CoWork.Core.Domain.Identity.Dtos.Responses;
using CoWork.Core.Domain.Identity.Entities.Roles;
using CoWork.Core.Domain.Identity.Queries;
using CoWork.Core.Domain.Identity.Validators;
using CoWork.Framework.Web;

namespace CoWork.Web.Api.Controllers.V1.Identity;

[ApiController]
[Authorize(Roles = ConstantRoles.Admin)]
[Route("api/v1/identity/users")]
[Area(AreaConstants.Identity)]
public class UserManagementController : BaseController
{
    [HttpGet]
    public async Task<Response<UserRoleListDto>> GetUserListAsync([FromQuery] UserListRequestDto model, CancellationToken cancellationToken)
    {
        var query = new GetUsersPagedListQuery(model.PageNumber, model.PageSize, model.SortField, model.SortOrder);

        var result = await Mediator.Send(query, cancellationToken);

        return result;
    }

    [HttpGet("{userId}")]
    public async Task<Response<UserDto>> GetUserDetail([FromRoute] long userId, CancellationToken cancellationToken)
    {
        var query = new GetUserDetailQuery() { UserId = userId };

        var result = await Mediator.Send(query, cancellationToken);

        return result;
    }

    [HttpGet("search")]
    public async Task<Response<UserRoleListDto>> GetFiltedUserListAsync([FromQuery] SearchUsersRequestDto model, CancellationToken cancellationToken)
    {
        if (model.IsNull())
        {
            return Response<UserRoleListDto>.Error(ErrorCode.BadRequest);
        }

        var query = new GetFilteredUsersPagedListQuery
        {
            HasEmailConfirmed = model.HasEmailConfirmed,
            IsPartOfEmail = model.IsPartOfEmail,
            IsPartOfLastName = model.IsPartOfLastName,
            IsPartOfName = model.IsPartOfName,
            IsPartOfUserName = model.IsPartOfUserName,
            IsUserId = model.IsUserId,
            ShowAllUsers = model.ShowAllUsers,
            TextToFind = model.TextToFind,
            UserIsActive = model.UserIsActive,
            UserIsLockedOut = model.UserIsLockedOut,
            PageNumber = model.PageNumber,
            PageSize = model.PageSize
        };

        var result = await Mediator.Send(query, cancellationToken);

        return result;
    }

    [HttpPost]
    public async Task<Response<bool>> CreateUser([FromBody] CreateUserRequestDto model, CancellationToken cancellationToken)
    {
        var validator = new CreateUserValidator();

        var validationResult = await validator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Response<bool>.Error(ErrorCode.ValidationError, validationResult.Errors.ToErrorModel());
        }

        var command = new CreateUserCommand(model.FirstName, model.LastName, model.UserName, model.Email, model.Password, model.PhoneNumber, model.RoleIds, model.IsActive);

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [HttpPut("{userId}")]
    public async Task<Response<bool>> EditUser([FromRoute] long userId, [FromBody] EditUserRequestDto model, CancellationToken cancellationToken)
    {
        var validator = new EditUserValidator();

        var validationResult = await validator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Response<bool>.Error(ErrorCode.ValidationError, validationResult.Errors.ToErrorModel());
        }

        var command = new EditUserCommand(userId,
                                          model.FirstName,
                                          model.LastName,
                                          model.UserName,
                                          model.Email,
                                          model.PhoneNumber,
                                          model.RoleIds,
                                          model.IsActive);

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [HttpPut("{userId}/roles")]
    public async Task<Response<bool>> ChangeUserRoles([FromRoute] long userId, [FromBody] ChangeUserRolesRequest model, CancellationToken cancellationToken)
    {
        var command = new ChangeUserRolesCommand(userId, model.RoleIds);

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [HttpPatch("{userId}/password")]
    public async Task<Response<bool>> ChangeUserPasswordAsync([FromRoute] long userId, [FromBody] ChangeUserPasswordDto model, CancellationToken cancellationToken)
    {
        var query = new ChangeUserPasswordCommand(model.NewPassword, model.ConfirmPassword, userId);

        var result = await Mediator.Send(query, cancellationToken);

        return result;
    }

    [HttpPatch("{userId}/active-status")]
    public async Task<Response<bool>> ChangeUserActiveStatus([FromRoute] long userId, [FromBody] ChangeUserActiveStatusRequest model, CancellationToken cancellationToken)
    {
        var command = new ChangeUserActiveStatusCommand(userId, model.IsActive);

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [HttpPatch("{userId}/lockout")]
    public async Task<Response<bool>> ChangeUserLockuotStatus([FromRoute] long userId, [FromBody] ChangeUserLockoutRequest model, CancellationToken cancellationToken)
    {
        var command = new ChangeUserLockoutCommand(userId, model.Lockout);

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }

    [HttpDelete]
    public async Task<Response<bool>> DeleteUser([FromBody] DeleteUserRequest model, CancellationToken cancellationToken)
    {
        var command = new DeleteUserCommand(model.UserId);

        var result = await Mediator.Send(command, cancellationToken);

        return result;
    }
}