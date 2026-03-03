namespace VideoGameApp.Api.Features.VideoGames;

public static class CreateVideoGame
{
    public record Command(string Title, string Genre, int ReleaseYear) : IRequest<Result<Response>>;
    public record Response(Guid Id);

    public class Handler(ApplicationDbContext context) : IRequestHandler<Command, Result<Response>>
    {
        public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
        {
            var videoGame = new VideoGame
            {
                Title = request.Title,
                Genre = request.Genre,
                ReleaseYear = request.ReleaseYear
            };

            context.VideoGames.Add(videoGame);

            await context.SaveChangesAsync(cancellationToken);

            return Result.Ok(new Response(videoGame.Id));
        }
    }

    public class Endpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/VideoGames", async (ISender sender, Command command) =>
            {
                var result = await sender.Send(command);
                return result.Value is not null
                    ? result.ToCreatedResult($"/api/VideoGames/{result.Value.Id}")
                    : result.ToHttpResult();
            })
            .WithTags("VideoGames")
            .WithName("CreateVideoGame")
            .Produces<Response>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status400BadRequest);
        }
    }
}
