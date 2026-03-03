namespace VideoGameApp.Api.Extensions;

public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result)
    {
        if (result is ValidationResult validationResult)
        {
            return Results.ValidationProblem(
                validationResult.Errors.ToDictionary(
                    e => e.PropertyName,
                    e => new[] { e.ErrorMessage }
                ),
                title: "Validation Error",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        return result.Success
            ? Results.Ok()
            : Results.Problem(
                detail: result.Error,
                statusCode: StatusCodes.Status400BadRequest
            );
    }

    public static IResult ToHttpResult<T>(this Result<T> result)
    {
        if (result is ValidationResult<T> validationResult)
        {
            return Results.ValidationProblem(
                validationResult.Errors.ToDictionary(
                    e => e.PropertyName,
                    e => new[] { e.ErrorMessage }
                ),
                title: "Validation Error",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        if (!result.Success)
        {
            return result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true
                ? Results.Problem(
                    detail: result.Error,
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Not Found"
                )
                : Results.Problem(
                    detail: result.Error,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Bad Request"
                );
        }

        return Results.Ok(result.Value);
    }

    public static IResult ToCreatedResult<T>(this Result<T> result, string locationUri)
    {
        if (result is ValidationResult<T> validationResult)
        {
            return Results.ValidationProblem(
                validationResult.Errors.ToDictionary(
                    e => e.PropertyName,
                    e => new[] { e.ErrorMessage }
                ),
                title: "Validation Error",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        return result.Success && result.Value is not null
            ? Results.Created(locationUri, result.Value)
            : Results.Problem(
                detail: result.Error ?? "Failed to create resource.",
                statusCode: StatusCodes.Status400BadRequest
            );
    }
}
