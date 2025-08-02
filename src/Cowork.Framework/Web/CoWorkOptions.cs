using Microsoft.Extensions.DependencyInjection;

namespace CoWork.Framework.Web;

public class CoWorkOptions
{
    public CoWorkOptions(IServiceCollection services)
    {
        Services = services;
    }

    public IServiceCollection Services { get; private set; }
}