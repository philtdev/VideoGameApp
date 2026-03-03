namespace VideoGameApp.Api.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToList();

        if (failures.Count != 0)
        {
            return CreateValidationResult<TResponse>(failures);
        }

        return await next();
    }

    private static TResponse CreateValidationResult<T>(List<FluentValidation.Results.ValidationFailure> failures)
    {
        var errors = failures
            .Select(f => new ValidationError(f.PropertyName, f.ErrorMessage))
            .ToArray();

        if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var resultType = typeof(T).GetGenericArguments()[0];
            var validationResultType = typeof(ValidationResult<>).MakeGenericType(resultType);
            var method = validationResultType.GetMethod(nameof(ValidationResult<object>.WithErrors));

            return (TResponse)method!.Invoke(null, [errors])!;
        }

        return (TResponse)(object)ValidationResult.WithErrors(errors);
    }
}
