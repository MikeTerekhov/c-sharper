# Practice Problem: Store API

You're extending a small ASP.NET Core Web API for a store. The database schema,
seed data, and models are already built — your job is to implement the 8 controller
actions described below. Nothing else needs to change.

Domain:
- **Category** has many **Products**
- **Customer** has many **Orders**
- **Order** has many **OrderItems**, each pointing at a **Product**

The database is SQLite, seeded automatically on startup (see `StoreApp/Data/StoreContext.cs`
for the exact seed data — you'll want to eyeball it before you start, since the tests
assert against specific values).

## Where to work

All 8 tasks are TODO comments in three files:

- `StoreApp/Controllers/ProductsController.cs` — tasks 1-3
- `StoreApp/Controllers/CustomersController.cs` — tasks 4-5
- `StoreApp/Controllers/OrdersController.cs` — tasks 6-8

Each TODO comment specifies the exact route and response shape. Match them exactly —
the self-check tests (see below) call those exact routes.

## Tasks, roughly in increasing difficulty

1. **GET /api/products** — list all products, optionally filtered by `?categoryId=`.
2. **GET /api/products/{id}** — get one product, 404 if missing.
3. **POST /api/products** — create a product, with validation.
4. **GET /api/customers/{id}/orders** — a customer's orders with their line items (join).
5. **GET /api/customers/top-spenders?count=N** — group + aggregate + sort + take.
6. **GET /api/orders/{id}/total** — sum of a single order's line items.
7. **POST /api/orders** — create an order with nested items, server computes prices.
8. **GET /api/orders/report/monthly** — group by month across the whole table.

This ramps from basic filtering/routing/status codes, through joins and validation,
into GroupBy/aggregate queries — a pretty typical spread for an interview take-home.

## Running the app

```
cd StoreApp
dotnet run
```

Then hit endpoints with curl, e.g.:

```
curl http://localhost:5xxx/api/products
```

(check the console output or `Properties/launchSettings.json` for the actual port)

## Checking your work

There's a self-check test suite that hits your endpoints over HTTP and asserts on
the seeded data — it does NOT contain or leak the implementation, just expected
inputs/outputs. Run it from the solution root:

```
dotnet test
```

Tests are grouped by task number in `StoreApp.Tests/`. Failing tests tell you
which task isn't done yet or isn't behaving correctly. Aim to get all green.

## Notes for interview-style practice

- Pick sensible HTTP status codes yourself (200, 201, 400, 404) — that's part of
  what's being evaluated.
- Use `[ApiController]` / `[Route]` / `[HttpGet]` / `[HttpPost]` attributes as you
  see fit — none are pre-applied to the controller classes.
- Try to avoid pulling entire tables into memory before filtering — write LINQ that
  would translate reasonably to SQL (this is the kind of thing interviewers probe on).
- Don't peek at the test file bodies until you're stuck or want to double check an
  edge case — treat it like a black box grader.
