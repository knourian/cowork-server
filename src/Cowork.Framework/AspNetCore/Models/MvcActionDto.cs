namespace CoWork.Framework.AspNetCore.Models;

public class MvcActionDto
{
    /// <summary>
    /// Returns the list of Attributes of the action method.
    /// </summary>
    [JsonIgnore]
    public IList<Attribute> ActionAttributes { get; set; } = new List<Attribute>();

    /// <summary>
    /// Returns `DisplayNameAttribute` value of the action method.
    /// </summary>
    public string ActionDisplayName { get; set; }

    /// <summary>
    /// It's set to `{ControllerId}:{ActionName}`
    /// </summary>
    public string ActionId => $"{ControllerId}:{ActionName}";

    /// <summary>
    /// Return ControllerActionDescriptor.ActionName
    /// </summary>
    public string ActionName { get; set; } = default!;

    /// <summary>
    /// It's set to `{AreaName}:{ControllerName}`
    /// </summary>
    public string ControllerId { get; set; } = default!;

    /// <summary>
    /// Returns true if the action method has an `AuthorizeAttribute`.
    /// </summary>
    public bool IsSecuredAction { get; set; }

    /// <summary>
    ///     The action method's HTTP method
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> HttpMethods { set; get; } = new List<string>();

    /// <summary>
    /// Returns `[{actionAttributes}]{ActionName}`
    /// </summary>
    public override string ToString()
    {
        const string attribute = "Attribute";
        var actionAttributes = string.Join(",",
            ActionAttributes.Select(a => a.GetType().Name.Replace(attribute, "", StringComparison.Ordinal)));
        return $"[{actionAttributes}]{ActionName}";
    }
}