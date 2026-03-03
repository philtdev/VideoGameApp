namespace VideoGameApp.Api.Features.VideoGames;

public static class GetVideoGame
{
    public record Query(Guid Id) : IRequest<Result<Response>>;
    public record Response(Guid Id, string Title, string Genre, int ReleaseYear);

    public class Handler(ApplicationDbContext context) : IRequestHandler<Query, Result<Response>>
    {
        public async Task<Result<Response>> Handle(Query request, CancellationToken cancellationToken)
        {
            var response = await context.VideoGames
                .Where(vg => vg.Id == request.Id)
                .Select(vg => new Response
                    (
                        vg.Id,
                        vg.Title,
                        vg.Genre,
                        vg.ReleaseYear
                    ))
                .FirstOrDefaultAsync(cancellationToken);

            return response is not null
                ? Result.Ok(response)
                : Result.Fail<Response>("Video game not found.");
        }
    }

    public class Endpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/VideoGames/{id:guid}", async (Guid id, ISender sender) =>
            {
                var result = await sender.Send(new Query(id));
                return result.ToHttpResult();
            })
            .WithTags("VideoGames")
            .WithName("GetVideoGame")
            .Produces<Response>()
            .ProducesProblem(StatusCodes.Status404NotFound);
        }
    }
}