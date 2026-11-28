---
name: test-pattern
description: Write or review xUnit unit and PostgreSQL integration tests in this repository, choosing the correct test project and test double strategy.
---

# Test pattern

Choose the test project by the behavior under test.

## Unit tests

Use `Starter.UnitTests` for Domain invariants and Application handler decisions.

- Keep tests fast and independent of Docker, networking, the filesystem, and the real clock.
- Use small purpose-built fakes for Application ports when their configured input and captured output make handler behavior clear.
- Assert typed outcomes and externally observable state, not private implementation steps.
- Cover boundary values for value objects.

## Integration tests

Use `Starter.IntegrationTests` for EF Core mappings, repository queries, migrations, constraints, interceptors, and PostgreSQL-specific behavior.

- Use the shared Testcontainers PostgreSQL fixture; do not substitute EF Core InMemory or SQLite for PostgreSQL coverage.
- Apply migrations when testing the persisted model.
- Isolate database state between tests.
- Use `FakeTimeProvider` for deterministic timestamp behavior.
- Test both the successful path and database-enforced failure paths such as uniqueness races.

## Style and verification

- Name tests after the behavior and result, for example `CreateRejectsAnEmailLongerThan254Characters`.
- Follow Arrange/Act/Assert with whitespace rather than comments unless the test is genuinely complex.
- Avoid shared mutable test state and order dependencies.
- Run the narrow project while iterating, then run `dotnet test` before committing.
