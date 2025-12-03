using System.Linq.Expressions;
using System.Reflection;

namespace Course.Profile.API.Extensions;

public static class CommonExtensions
{
    public static Delegate CreateDelegate(this MethodInfo method, object target)
    {
        var delegateType = Expression.GetDelegateType(method.GetParameters()
                    .Select(p => p.ParameterType)
                    .Concat([method.ReturnType])
                    .ToArray());

        return method.CreateDelegate(delegateType, method.IsStatic ? null : target);
    }
}