# InterviewPractice — Store API

Practice project for an ASP.NET Core MVC + EF Core/LINQ interview.
See [TASKS.md](TASKS.md) for the actual problem — start there.

## Structure

- `StoreApp/` — the app. Models, DbContext (with seed data), and Program.cs are done.
  `Controllers/*.cs` have 8 TODOs for you to implement.
- `StoreApp.Tests/` — self-check integration tests. Don't need to touch this;
  run it to see how you're doing.

## Commands

```
dotnet build              # from solution root, checks everything compiles
dotnet test                # runs the self-check suite against your implementation
dotnet run --project StoreApp   # runs the app so you can curl it manually
```

## Resetting

The app writes a `store.db` SQLite file next to `StoreApp.csproj` on first run.
If you want a clean slate, just delete it — it's re-seeded automatically on next
`dotnet run`. The test suite never touches this file; it uses its own isolated
in-memory database per test.
