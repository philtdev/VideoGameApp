namespace VideoGameApp.Api.Features.VideoGames;

public class UpdateVideoGameValidator : AbstractValidator<UpdateVideoGame.Command>
{
    public UpdateVideoGameValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Video game ID is required.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Genre)
            .NotEmpty()
            .WithMessage("Genre is required.")
            .MaximumLength(100)
            .WithMessage("Genre must not exceed 100 characters.");

        RuleFor(x => x.ReleaseYear)
            .GreaterThan(1950)
            .WithMessage("Release year must be after 1950.")
            .LessThanOrEqualTo(DateTime.UtcNow.Year + 5)
            .WithMessage($"Release year cannot be more than 5 years in the future.");
    }
}
