# Casino Minimal API

.NET 8 Minimal API with in-memory data and HTTP Basic authentication.

## Run

```bash
dotnet restore
dotnet build
dotnet run
```

Swagger UI: http://localhost:5050/swagger — click **Authorize** and enter `alice` / `password1` (or `bob` / `password2`).

Sample requests are in `CasinoApi.http` (Rider / VS / VS Code REST Client).

## Endpoints

| Method | Route | Auth | Result |
|---|---|---|---|
| GET | `/api/games` | public | seeded games |
| POST | `/api/bets` | Basic | `200` bet, `400` on invalid amount / unknown game / hourly limit |
| GET | `/api/my-bets` | Basic | caller's bets only |
| GET | `/api/games/{id}/bets` | Basic | bets for that game, `404` if the game is unknown |

```bash
curl http://localhost:5050/api/games

curl -X POST http://localhost:5050/api/bets \
  -H "Authorization: Basic $(echo -n alice:password1 | base64)" \
  -H "Content-Type: application/json" \
  -d '{"gameId":1,"amount":10}'

curl http://localhost:5050/api/my-bets \
  -H "Authorization: Basic $(echo -n alice:password1 | base64)"
```

## Structure

```
Authentication/BasicAuthenticationHandler.cs   header parsing, Base64 decode, claims, 401 challenge
Services/                                      business rules (UserService, GameService, BetService)
Models/                                        one record per file + ErrorCodes
Data/CasinoData.cs                             seed data
Swagger/BasicAuthOperationFilter.cs            lock icon only on protected endpoints
Program.cs                                     DI, pipeline, thin endpoints
```

## Design notes

- **Separation of concerns** — endpoints only read the username from the principal, call a service and map the result/exception to an HTTP response.
- **Error contract** — every 400/401/404 returns `{ "code": "...", "message": "..." }`. Codes: `invalid_amount`, `game_not_found`, `bet_limit_exceeded`, `unauthorized`.
- **One bet per game per hour** — enforced in `BetService.PlaceBet` using an injected `TimeProvider`, so the rule is testable with a fake clock.
- **Thread safety** — the static bet list is guarded by a lock; the hourly check, Id assignment and insert happen atomically, and reads return snapshots.
- **Basic auth details** — scheme match is case-insensitive; credentials are split on the first `:` (RFC 7617: passwords may contain colons); the 401 response includes `WWW-Authenticate: Basic`.
- **.NET 8** — the skeleton targets .NET 6/7, which are out of support. The only change this forces is the handler constructor: the `ISystemClock` overload is obsolete in .NET 8.
- `Bet` gets a `PlacedAt` field so the hourly rule can be enforced.

## Production caveats (out of scope for the exercise)

Plain-text passwords and non-constant-time comparison, Basic auth over HTTP (needs HTTPS), and in-memory state that is lost on restart and not shared between instances.
