namespace VideoGameApp.Api.Abstractions;

public sealed class ValidationResult : Result
{
    public ValidationError[] Errors { get; }

    private ValidationResult(ValidationError[] errors)
        : base(false, "One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public static ValidationResult WithErrors(ValidationError[] errors) => new(errors);
}

public sealed class ValidationResult<T> : Result<T>
{
    public ValidationError[] Errors { get; }

    private ValidationResult(ValidationError[] errors)
        : base(default, false, "One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public static ValidationResult<T> WithErrors(ValidationError[] errors) => new(errors);
}

public record ValidationError(string PropertyName, string ErrorMessage);
