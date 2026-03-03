namespace VideoGameApp.Api.Abstractions.Mediator;

public class Sender(IServiceProvider provider) : ISender
{
    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var requestType = request.GetType();
        var responseType = typeof(TResponse);
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);

        // Get the concrete behavior type for this specific request/response pair
        var behaviorInterfaceType = typeof(IPipelineBehavior<,>).MakeGenericType(requestType, responseType);

        var behaviors = provider.GetServices(behaviorInterfaceType);
        var behaviorsList = new List<object>();

        foreach (var behavior in behaviors)
        {
            if (behavior != null)
                behaviorsList.Add(behavior);
        }

        if (behaviorsList.Count != 0)
        {
            RequestHandlerDelegate<TResponse> pipeline = async () =>
            {
                dynamic handler = provider.GetRequiredService(handlerType);
                return await handler.Handle((dynamic)request, cancellationToken);
            };

            // Build the pipeline in reverse order
            for (int i = behaviorsList.Count - 1; i >= 0; i--)
            {
                var behavior = behaviorsList[i];
                var currentPipeline = pipeline;

                pipeline = () =>
                {
                    var behaviorMethod = behavior.GetType().GetMethod("Handle");
                    var result = behaviorMethod!.Invoke(behavior, new object[] 
                    { 
                        request, 
                        currentPipeline, 
                        cancellationToken 
                    });
                    return (Task<TResponse>)result!;
                };
            }

            return await pipeline();
        }

        dynamic directHandler = provider.GetRequiredService(handlerType);
        return await directHandler.Handle((dynamic)request, cancellationToken);
    }
}
