using MediatR;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

using CoWork.Framework.Contracts;

namespace CoWork.Framework.Web;

public class BaseController : ControllerBase
{
    private IMediator _mediator;
    private IHttpContextAccessor _httpContextAccessor;
    private IUserInfo _userInfo;
    protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();
    protected IHttpContextAccessor HttpContextAccessor => _httpContextAccessor ??=
        HttpContext.RequestServices.GetRequiredService<IHttpContextAccessor>();

    protected IUserInfo UserInfo => _userInfo ??= HttpContext.RequestServices.GetRequiredService<IUserInfo>();

}