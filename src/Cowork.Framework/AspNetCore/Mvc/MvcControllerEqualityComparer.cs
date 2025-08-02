namespace CoWork.Framework.AspNetCore.Mvc;
/// <summary>
///     A Controller Dto IEqualityComparer
/// </summary>
public class MvcControllerEqualityComparer : IEqualityComparer<MvcControllerDto>
{

    /// <summary>
    ///     A Controller Dto IEqualityComparer
    /// </summary>
    public bool Equals(MvcControllerDto x, MvcControllerDto y)
    {
        if (ReferenceEquals(x, y))
        {
            return true;
        }

        if (ReferenceEquals(x, null))
        {
            return false;
        }

        if (ReferenceEquals(y, null))
        {
            return false;
        }

        if (x.GetType() != y.GetType())
        {
            return false;
        }

        return string.Equals(x.AreaName, y.AreaName, StringComparison.Ordinal) &&
               string.Equals(x.ControllerName, y.ControllerName, StringComparison.Ordinal);
    }

    /// <summary>
    ///     A Controller Dto IEqualityComparer
    /// </summary>
    public int GetHashCode(MvcControllerDto obj)
    {
        if (obj == null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        return HashCode.Combine(obj.AreaName, obj.ControllerName);
    }
}
