namespace VideoGameApp.Api.Features.VideoGames;

public static class DeleteVideoGame
{
    public record Command(Guid Id) : IRequest<Result>;

    public class Handler(ApplicationDbContext context) : IRequestHandler<Command, Result>
    {
        public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
        {
            var rowsAffected = await context.VideoGames
                .Where(vg => vg.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            return rowsAffected > 0
                ? Result.Ok()
                : Result.Fail("Video game not found.");
        }
    }

    public class Endpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/api/VideoGames/{id:guid}", async (ISender sender, Guid id) =>
            {
                var result = await sender.Send(new Command(id));
                return result.ToHttpResult();
            })
            .WithTags("VideoGames")
            .WithName("DeleteVideoGame")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
        }
    }
}
