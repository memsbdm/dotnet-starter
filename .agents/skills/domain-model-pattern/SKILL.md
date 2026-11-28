---
name: domain-model-pattern
description: Create or review Domain entities and value objects in this repository, including invariants, normalization, typed failures, identifiers, and timestamps.
---

# Domain model pattern

Place entities in `Starter.Domain/Entities/` and value objects in `Starter.Domain/ValueObjects/`.

Use a factory when value-object creation can fail:

```csharp
public sealed class ThingName
{
    public string Value { get; }

    private ThingName(string value)
    {
        Value = value;
    }

    public static OneOf<ThingName, InvalidThingName> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new InvalidThingName("Name cannot be empty.");
        }

        return new ThingName(value.Trim());
    }
}

public sealed record InvalidThingName(string Message);
```

## Rules

- Keep invariants and normalization with the type that owns them.
- Make invalid states difficult to construct; use private constructors and factories where appropriate.
- Treat expected invalid input as a typed result, not an exception.
- Do not reference transport, persistence, configuration, logging, or dependency-injection types.
- Use `Guid.CreateVersion7()` for new aggregate identifiers unless the domain requires another identity strategy.
- Entities implementing `IHasTimestamps` expose `CreatedAt` and `UpdatedAt`; Infrastructure sets them using `TimeProvider`.
- A private parameterless constructor is acceptable when EF Core materialization requires it.
- Do not add persistence attributes to domain types; configure mappings in Infrastructure.

Write boundary-focused unit tests for every invariant and normalization rule.
