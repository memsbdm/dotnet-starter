---
name: application-feature-pattern
description: Create or review Application-layer feature slices in this repository, including commands, typed results, handlers, and required abstractions.
---

# Application feature pattern

Place a use case in `Starter.Application/Features/<Feature>/`. A small slice may keep its command, success type, expected error types, and handler in one file.

```csharp
public sealed record CreateThingCommand(string? Name);
public sealed record CreateThingSuccess(Thing Thing);
public sealed record ThingAlreadyExists;

public sealed class CreateThingHandler(IThingRepository repository)
{
    public async Task<OneOf<CreateThingSuccess, ThingAlreadyExists, InvalidThing>> Handle(
        CreateThingCommand command,
        CancellationToken cancellationToken)
    {
        var nameResult = ThingName.Create(command.Name);
        if (!nameResult.TryPickT0(out var name, out var invalidName))
        {
            return invalidName;
        }

        var thing = new Thing(name);
        if (!await repository.TryCreate(thing, cancellationToken))
        {
            return new ThingAlreadyExists();
        }

        return new CreateThingSuccess(thing);
    }
}
```

## Rules

- Commands carry use-case input and contain no HTTP types.
- Return explicit success and expected failure types. Do not use exceptions for normal validation, not-found, conflict, or invalid-credential outcomes.
- Let Domain value objects validate and normalize their own values.
- Declare required ports under `Abstractions/<Concern>/`; implement them in Infrastructure.
- Do not reference ASP.NET Core, EF Core, PostgreSQL, configuration, or concrete Infrastructure services.
- Pass cancellation tokens through every asynchronous abstraction call.
- Keep the handler focused on one use case. Extract only when another feature genuinely shares a concept.

Add or update handler unit tests for each result branch.
