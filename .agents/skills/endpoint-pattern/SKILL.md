---
name: endpoint-pattern
description: Create or review ASP.NET Core Minimal API endpoints in this repository, including request types, handler delegation, authorization, and typed HTTP result mapping.
---

# Endpoint pattern

Keep each endpoint in `Starter.Api/Features/<Feature>/<Name>Endpoint.cs`. Keep the request record beside the endpoint when it is used only there.

Expose a mapping extension and a private handler:

```csharp
public static RouteHandlerBuilder MapCreateThingEndpoint(this IEndpointRouteBuilder endpoints)
{
    return endpoints.MapPost("/things", Handle);
}

private static async Task<IResult> Handle(
    Request request,
    CreateThingHandler handler,
    CancellationToken cancellationToken)
{
    var result = await handler.Handle(
        new CreateThingCommand(request.Name),
        cancellationToken);

    return result.Match<IResult>(
        (CreateThingSuccess success) => Results.Created($"/things/{success.Thing.Id}"),
        (InvalidThing error) => Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["name"] = [error.Message],
        }));
}
```

## Rules

- Endpoint code owns HTTP input, authentication state, status codes, cookies, and response bodies.
- Application handlers own business orchestration. Do not duplicate domain validation in annotations or endpoint conditionals.
- Match every typed Application result explicitly. Adding a new outcome should force the endpoint to choose an HTTP representation.
- Use `Results.ValidationProblem` for field validation and `Results.Problem` for other problem-details responses.
- Pass the request cancellation token into the handler.
- Apply `.RequireAuthorization()` while mapping the route.
- Group related maps in `Features/<Feature>/Endpoints.cs` and call only the group map from `Program.cs`.
- Never include passwords, hashes, cookies, tokens, or sensitive request bodies in logs or telemetry.

Read `docs/architecture.md` when a change affects layer ownership.
