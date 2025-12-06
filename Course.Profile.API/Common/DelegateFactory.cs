using System.Linq.Expressions;

namespace Course.Profile.API.Common;
public static class EndpointDelegateFactory
{
    public static Delegate CreateExecuteAsyncDelegate(
        object target,
        MethodInfo method)
    {
        var parameters = method.GetParameters();

        // Método esperado: Task<IResult> ExecuteAsync(TRequest request, CancellationToken ct)
        if (parameters.Length != 2)
            throw new InvalidOperationException("ExecuteAsync must have exactly 2 parameters");

        var requestParam = parameters[0];
        var ctParam = parameters[1];

        bool requestIsEmpty = requestParam.ParameterType == typeof(Empty);

        if (requestIsEmpty)
        {
            // Delegate reducido: Func<CancellationToken, Task<IResult>>
            var ct = Expression.Parameter(typeof(CancellationToken), "ct");

            // call: ExecuteAsync(Empty.Instance, ct)
            var emptyConstant = Expression.Constant(new Empty());

            var call = Expression.Call(
                Expression.Constant(target),
                method,
                emptyConstant,
                ct);

            var lambda = Expression.Lambda<Func<CancellationToken, Task<IResult>>>(call, ct);
            return lambda.Compile();
        }
        else
        {
            // delegate normal: Func<TRequest, CancellationToken, Task<IResult>>
            var req = Expression.Parameter(requestParam.ParameterType, "req");
            var ct = Expression.Parameter(typeof(CancellationToken), "ct");

            var call = Expression.Call(
                Expression.Constant(target),
                method,
                req,
                ct);

            // Construir delegate en tiempo de ejecución:
            var delegateType = Expression.GetDelegateType(
                new[] { requestParam.ParameterType, typeof(CancellationToken), typeof(Task<IResult>) });

            return Expression.Lambda(delegateType, call, req, ct).Compile();
        }
    }

    internal static Delegate CreateEndpointHandler2(this MethodInfo method, object target)
    {
        var parameters = method.GetParameters();

        var delegateParamTypes = new List<Type>();
        var delegateParams = new List<ParameterExpression>();
        var callArgs = new List<Expression>();

        foreach (var p in parameters)
        {
            if (p.ParameterType == typeof(Empty))
            {
                callArgs.Add(Expression.Constant(default(Empty)));
                continue;
            }

            var pe = Expression.Parameter(p.ParameterType, p.Name);
            delegateParams.Add(pe);
            delegateParamTypes.Add(p.ParameterType);
            callArgs.Add(pe);
        }

        // method.Invoke(target, args) — versión segura
        var invokeExpr =
            Expression.Convert(
                Expression.Call(
                    Expression.Constant(method),
                    typeof(MethodInfo).GetMethod(nameof(MethodInfo.Invoke))!,
                    Expression.Constant(target),
                    Expression.NewArrayInit(typeof(object),
                        callArgs.Select(x => Expression.Convert(x, typeof(object)))
                    )
                ),
                method.ReturnType
            );

        var delegateType = Expression.GetDelegateType(
            delegateParamTypes.Append(method.ReturnType).ToArray()
        );

        return Expression.Lambda(delegateType, invokeExpr, delegateParams).Compile();
    }

    public static Delegate CreateDelegateWithFixedArgs(
    MethodInfo method,
    object target,
    params object[] fixedArgs)
    {
        var allParams = method.GetParameters();

        // parámetros "visibles" (los que NO están fijados)
        var visibleParams = allParams
            .Skip(fixedArgs.Length)
            .Select(p => Expression.Parameter(p.ParameterType, p.Name))
            .ToArray();

        // argumentos pasados al método original
        var callArgs = new List<Expression>();

        // agregar args fijos primero
        foreach (var value in fixedArgs)
            callArgs.Add(Expression.Constant(value));

        // agregar args visibles luego
        callArgs.AddRange(visibleParams);

        // target (null si es static)
        Expression instance = target != null
            ? Expression.Constant(target)
            : null;

        var call = Expression.Call(instance, method, callArgs);

        var delegateType = Expression.GetDelegateType(
            visibleParams.Select(p => p.Type)
                .Append(method.ReturnType)
                .ToArray()
        );

        return Expression.Lambda(delegateType, call, visibleParams).Compile();
    }

}
