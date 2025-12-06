using System.Linq.Expressions;

namespace Course.Profile.API.Extensions;

public static class CommonExtensions
{
    private const Empty EmptyValue = default;

    internal static Delegate CreateDelegate(this MethodInfo method, object target)
    {
        var delegateType = Expression.GetDelegateType(method.GetParameters()
                    .Select(p => p.ParameterType)
                    .Where(type => type != typeof(Empty))
                    .Concat([method.ReturnType])
                    .ToArray());

        return method.CreateDelegate(delegateType, method.IsStatic ? null : target);
    }

    internal static Delegate CreateEndpointHandler(this MethodInfo method, object target)
    {
        var parameters = method.GetParameters();
        List<Expression> expressions = new List<Expression>();
        List<ParameterExpression> parameterExpressions = new List<ParameterExpression>();
        List<Type> allowedTypes = new List<Type>();

        foreach (var parameter in parameters)
        {
            var paramType = parameter.ParameterType;
            var isEmptyType = paramType == typeof(Empty);
            Expression expression = default;

            if (isEmptyType)
            {
                expression = Expression.Constant(new Empty());
            }
            else
            {
                expression = Expression.Parameter(paramType, parameter.Name);
                allowedTypes.Add(paramType);
                parameterExpressions.Add(expression as ParameterExpression);
            }
            expressions.Add(expression);
        }

        var callback = Expression.Call(Expression.Constant(target), method, expressions);

        Type[] delegateTypes = [..allowedTypes, method.ReturnType];
        var delegateType = Expression.GetDelegateType(delegateTypes);

        return Expression.Lambda(delegateType, callback, parameterExpressions).Compile();
    }

    internal static Type GetRootType(this Type type)
    {
        if (type.BaseType is null || type.BaseType == typeof(object))
            return type;

        return type.BaseType.GetRootType();
    }
}