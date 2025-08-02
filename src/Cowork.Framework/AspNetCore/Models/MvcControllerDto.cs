namespace CoWork.Framework.AspNetCore.Models;
public class MvcControllerDto
{
    /// <summary>
    /// Return `AreaAttribute.RouteValue`
    /// </summary>
    public string AreaName { get; set; }

    /// <summary>
    /// Returns the list of the Controller's Attributes.
    /// </summary>
    [JsonIgnore]
    public IList<Attribute> ControllerAttributes { get; set; } = new List<Attribute>();

    /// <summary>
    /// Returns the `DisplayNameAttribute` value
    /// </summary>
    public string ControllerDisplayName { get; set; }

    /// <summary>
    /// It's set to `{AreaName}:{ControllerName}`
    /// </summary>
    public string ControllerId => $"{(AreaName.IsNullOrWhiteSpace() ? "" : $"{AreaName}:")}{ControllerName}";

    /// <summary>
    /// Return ControllerActionDescriptor.ControllerName
    /// </summary>
    public string ControllerName { get; set; } = default!;

    /// <summary>
    /// Returns the list of the Controller's action methods.
    /// </summary>
    public IList<MvcActionDto> MvcActions { get; set; } = new List<MvcActionDto>();

    /// <summary>
    /// Returns `[{controllerAttributes}]{AreaName}.{ControllerName}`
    /// </summary>
    public override string ToString()
    {
        const string attribute = "Attribute";
        var controllerAttributes = string.Join(",",
            ControllerAttributes.Select(a => a.GetType().Name.Replace(attribute, "", StringComparison.Ordinal)));
        return $"[{controllerAttributes}]{AreaName}.{ControllerName}";
    }
}
