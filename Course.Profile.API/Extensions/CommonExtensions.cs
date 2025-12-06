using System.Linq.Expressions;

namespace Course.Profile.API.Extensions;

public static class CommonExtensions
{
    /// <summary>
    /// Handles the root base class.
    /// </summary>
    /// <param name="type">The current type.</param>
    /// <returns>The root base class.</returns>
    internal static Type GetRootType(this Type type)
    {
        if (type.BaseType is null || type.BaseType == typeof(object))
            return type;

        return type.BaseType.GetRootType();
    }
}