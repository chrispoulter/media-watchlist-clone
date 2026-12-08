# Media Watchlist

A full-stack app for searching movies and TV shows on [TMDB](https://www.themoviedb.org/) and keeping a personal watchlist. .NET minimal API with EF Core and PostgreSQL, a React SPA, and Aspire for local development.

## Features

- **Search.** Search TMDB for movies and TV shows as you type. Results already in your watchlist are marked, and can be added or removed from the search page.
- **Watchlist.** Keep up to 100 movies and TV shows in a list, and drag them into the order you want to watch them.
- **Accounts.** Email and password registration with email confirmation and password reset, optional Google sign-in, linking Google to an existing account, two-factor authentication with recovery codes, and account deletion.

## Projects

| Project                           | Description                                                                                                     |
| --------------------------------- | --------------------------------------------------------------------------------------------------------------- |
| `MediaWatchlist.Server`           | .NET 11 minimal API with Identity cookie auth, EF Core and Scalar at `/scalar`. Also serves the built client.   |
| `MediaWatchlist.Data`             | EF Core DbContext, entities and migrations, shared by the server and the migration service.                     |
| `MediaWatchlist.MigrationService` | Console job that applies pending EF Core migrations to the database, then exits. Runs before the server starts. |
| `MediaWatchlist.Client`           | React 19 app built with Vite, React Router, TanStack Query, shadcn/ui and Tailwind CSS.                         |
| `MediaWatchlist.AppHost`          | Aspire app host for local development.                                                                          |
| `MediaWatchlist.ServiceDefaults`  | Shared Aspire setup: OpenTelemetry, health checks, service discovery and resilience.                            |

## Getting started

### Prerequisites

- .NET SDK 11 (see `global.json`)
- Node.js 26
- Docker, which Aspire uses to run PostgreSQL and Mailpit
- A [TMDB](https://www.themoviedb.org/) API read access token (see [TMDB](#tmdb))

### Run the app

```
dotnet run --project MediaWatchlist.AppHost
```

Aspire starts PostgreSQL, Mailpit, the migration service, the server (`server`) and the Vite dev server (`client`). When they're up:

- Client: http://localhost:5173
- API docs (Scalar): the `server` resource's link in the Aspire dashboard
- Mailpit, which receives confirmation and password reset emails: http://localhost:8025

The migration service applies migrations and exits, and the server starts once it has finished. Search needs a TMDB token, so set one up first.

> PostgreSQL (5432) and Mailpit (1025 and 8025) use fixed host ports and persistent containers. Stop anything else that uses those ports, or change them in `MediaWatchlist.AppHost/AppHost.cs`.

You can also run everything with `docker compose up`, which builds the two app images (server and migrations) and serves the app on http://localhost:5257. Set `TMDB_API_READ_TOKEN` in your shell, or in a `.env` file next to `docker-compose.yml` (Git ignores it), first; Compose stops with an error if it's missing. The apps send logs, traces and metrics to a standalone Aspire dashboard at http://localhost:18888.

## Configuration

`appsettings.json` in each project lists every setting, with blank values where you need to supply your own. To override them locally, create an `appsettings.Development.json` next to it. Git ignores these files. You can also use user secrets (the server has these set up) or environment variables such as `Authentication__Google__ClientId`.

### Google sign-in

Google sign-in is optional. It's turned on only when `Authentication:Google:ClientId` is set.

1. In Google Cloud Console, go to **APIs & Services → Credentials** and create an OAuth client ID of type **Web application**.
2. Add these authorised redirect URIs. The callback always goes through the site's origin (Vite proxies `/api` in development):
   - `http://localhost:5173/api/signin-google`
   - `https://<site host>/api/signin-google`
3. Put the credentials in `MediaWatchlist.Server/appsettings.Development.json`:

   ```json
   {
     "Authentication": {
       "Google": {
         "ClientId": "<client id>",
         "ClientSecret": "<client secret>"
       }
     }
   }
   ```

### TMDB

Search uses the TMDB API by default, and needs `MediaProvider:Tmdb:ApiReadToken`.

1. Create a free account at [themoviedb.org](https://www.themoviedb.org/), then go to **Settings → API** and request an API key.
2. Copy the **API Read Access Token** (the long token, not the short API key).
3. Put it in `MediaWatchlist.Server/appsettings.Development.json`, or in the server's user secrets:

   ```json
   {
     "MediaProvider": {
       "Tmdb": {
         "ApiReadToken": "<read access token>"
       }
     }
   }
   ```

`MediaProvider:Tmdb:ApiUrl` and `MediaProvider:Tmdb:ImageUrl` default to TMDB's API and its 300px-wide poster images, and rarely need changing.

### Email

The server sends email over SMTP using the `Mail` connection string, for example `Endpoint=smtp://localhost:1025`. `Email:FromAddress` and `Email:FromName` are the sender address and display name. `Email:SiteUrl` is the site's URL used for links in emails. Aspire sets `Email:SiteUrl` for you.

### Client runtime config

Any server setting whose name starts with `VITE_`, such as the environment variable `VITE_FEATURE_X`, is sent to the client at runtime. `index.html` loads `/env.js` (mapped in `ClientConfigExtensions`), which sets `window.__ENV__`, and `MediaWatchlist.Client/src/lib/config.ts` merges it over the build-time `import.meta.env` and validates it. You can change these values without rebuilding the image. Add new keys to the schema in `config.ts`.

## How it works

### Authentication and hosting

In production the server serves the client's static files itself, so the SPA and every API endpoint (mapped under `/api`) share one origin. This keeps the Identity cookie first-party. In development, Vite proxies `/api/*` and `/env.js` to the server (`API_URL`).

The Vite proxy in development, and the hosting ingress in production, send `X-Forwarded-*` headers. The server reads them in `ForwardedHeadersExtensions` so it can build correct external login redirect URIs. Unknown `/api/*` routes return 404, and any other unknown path falls back to `index.html` for client-side routing.

Static files are served by `StaticFileExtensions`. Files under `/assets` have content-hashed names, so they're cached for a year as `immutable`. Everything else, including `index.html`, is sent with `Cache-Control: no-cache`, so browsers revalidate it and pick up a new deploy straight away. `/env.js` is sent with `Cache-Control: no-store`, so a changed `VITE_*` setting reaches browsers without a deploy, and Cloudflare doesn't cache it.

### Search and watchlist

Search goes through the server to a media provider, and results are cached for a few minutes so repeated searches don't call the provider again. Adding a title to the watchlist stores a copy of its details, so viewing the watchlist never calls the provider.

TMDB is the only provider today, but it sits behind `IMediaProvider` (`MediaWatchlist.Server/Common/MediaProviders`), and `MediaProvider:Provider` chooses which one is used. Each title is saved with a provider ID made of the provider's `Source` and its own ID for the title, such as `tmdb:603`. To add a provider:

1. Implement `IMediaProvider` in a folder under `Providers`, with a `Source` that never changes once items are saved.
2. Register it in `MediaProviderExtensions.AddMediaProvider` under a new `MediaProvider:Provider` name, with its settings in `MediaProvider:<Name>`.

Watchlist items keep their provider ID, so switching providers doesn't affect items already saved.

## Development

### Database migrations

Migrations are in `MediaWatchlist.Data/Migrations`, next to the DbContext. `.config/dotnet-ef.json` sets the default project and startup project for `dotnet ef`. To add one:

```
dotnet tool restore
dotnet ef migrations add <Name>
```

The server doesn't apply migrations itself. `MediaWatchlist.MigrationService` applies them: through Aspire locally, as a `docker compose` service that the server waits for, and as an Azure Container Apps job that the deploy pipeline starts in production.

### Formatting and linting

```
dotnet csharpier format .

cd MediaWatchlist.Client
npm run lint
npm run format
```

## Deployment

On every push to `main`, `develop`, `feature/**`, `release/**` and `hotfix/**`, GitHub Actions builds and lints everything and pushes two images to GitHub Container Registry: `-server` and `-migrations`.

In production:

- **Migrations:** set `ConnectionStrings__Database` and run it as a manually triggered job, for example an Azure Container Apps job named by the `AZURE_MIGRATIONS_JOB` variable. The deploy pipeline updates the job's image, starts it and waits for that execution to succeed before updating the other containers. If the execution fails, or the step doesn't finish within 4 minutes, the deploy stops. The job's replica timeout (120s) must stay below that limit.
- **Server:** run the `-server` image as a container app with external ingress on port 8080, for example the Azure Container App named by the `AZURE_SERVER_APP` variable. It serves both the API and the client. Set `ConnectionStrings__Database`, `ConnectionStrings__Mail`, `Email__SiteUrl` (the site's public URL), `Email__FromAddress`, `MediaProvider__Tmdb__ApiReadToken` (stored as a secret) and `DataProtection__Certificate` (a base64-encoded PFX with an empty password, stored as a secret, which encrypts the data protection keys in the database; use a different one per environment). Optionally, set `Authentication__Google__*` and any `VITE_*` client settings.

## Attribution

This product uses the TMDB API but is not endorsed or certified by TMDB.

## License

MIT. See [LICENSE](LICENSE).
