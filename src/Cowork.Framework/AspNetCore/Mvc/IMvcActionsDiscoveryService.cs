namespace CoWork.Framework.AspNetCore.Mvc;
public interface IMvcActionsDiscoveryService
{
    /// <summary>
    /// Returns the list of all of the controllers and action methods of an MVC application.
    /// </summary>
    ICollection<MvcControllerDto> MvcControllers { get; }

    /// <summary>
    /// Returns the list of all of the controllers and action methods of an MVC application which have AuthorizeAttribute and the specified policyName.
    /// </summary>
    ICollection<MvcControllerDto> GetAllSecuredControllerActionsWithPolicy(string policyName);
}
