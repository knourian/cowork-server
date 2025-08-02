using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using CoWork.Framework.Web;

namespace CoWork.Web.Api.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[AllowAnonymous]
public class HomeController : BaseController
{
    [HttpGet("")]
    public Response<string> Index()
    {
        return Response<string>.Success($"CoWork ({Assembly.GetExecutingAssembly().GetName().Version})");
    }
}