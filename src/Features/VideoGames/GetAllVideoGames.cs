namespace VideoGameApp.Api.Features.VideoGames;

public static class GetAllGames
{
    public record Query : IRequest<Result<IEnumerable<Response>>>;
    public record Response(Guid Id, string Title, string Genre, int ReleaseYear);

    public class Handler(ApplicationDbContext context) : IRequestHandler<Query, Result<IEnumerable<Response>>>
    {
        public async Task<Result<IEnumerable<Response>>> Handle(Query request, CancellationToken cancellationToken)
        {
            var videoGames = await context.VideoGames
                .Select(vg => new Response
                    (
                        vg.Id,
                        vg.Title,
                        vg.Genre,
                        vg.ReleaseYear
                    ))
                .ToListAsync(cancellationToken);

            return Result.Ok<IEnumerable<Response>>(videoGames);
        }
    }

    public class Endpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/VideoGames", async (ISender sender) =>
            {
                var result = await sender.Send(new Query());
                return result.ToHttpResult();
            })
            .WithTags("VideoGames")
            .WithName("GetAllVideoGames")
            .Produces<IEnumerable<Response>>();
        }
    }
}
