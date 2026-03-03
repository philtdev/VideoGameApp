namespace VideoGameApp.Api.Features.VideoGames;

public static class UpdateVideoGame
{
    public record Command(Guid Id, string Title, string Genre, int ReleaseYear) : IRequest<Result>;

    public class Handler(ApplicationDbContext context) : IRequestHandler<Command, Result>
    {
        public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
        {
            var rowsAffected = await context.VideoGames
                .Where(vg => vg.Id == request.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(vg => vg.Title, request.Title)
                    .SetProperty(vg => vg.Genre, request.Genre)
                    .SetProperty(vg => vg.ReleaseYear, request.ReleaseYear),
                    cancellationToken);

            return rowsAffected > 0
                ? Result.Ok()
                : Result.Fail("Video game not found.");
        }
    }

    public class Endpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/api/VideoGames/{id:guid}", async (ISender sender, Guid id, Command command) =>
            {
                var result = await sender.Send(command with { Id = id });
                return result.ToHttpResult();
            })
            .WithTags("VideoGames")
            .WithName("UpdateVideoGame")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
        }
    }
}
