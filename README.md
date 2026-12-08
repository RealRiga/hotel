# hotel

## Deploy the ASP.NET Core API to Cloudflare Containers

This deploys the API in `HotelApi/`; it does not deploy the Blazor frontend.
Cloudflare Containers can run the .NET Docker image, but they require the
Workers Paid plan (currently $5/month) and may incur additional metered charges;
review [Cloudflare Container pricing](https://developers.cloudflare.com/containers/platform/pricing/)
before deploying. Requests use a Worker and a Durable Object to start and route
to the container. The Durable Object's SQLite storage is for Cloudflare's
container coordination; hotel, booking, and account data are stored in Supabase.

### 1. Create a Supabase PostgreSQL database

1. Create a Supabase project and open **Connect**.
2. Select **Session pooler** and copy its host, port, user, and database name.
   Cloudflare containers use this external connection to Supabase.
3. Use those values to form an Npgsql connection string:

   ```text
   Host=POOLER_HOST;Port=5432;Database=postgres;Username=POOLER_USER;Password=DATABASE_PASSWORD;SSL Mode=Require
   ```

   Use the exact pooler username shown by Supabase. If the database password
   contains a semicolon, quote/escape it according to Npgsql connection-string
   syntax. Do not commit the connection string.

The API creates its tables and initial seed data at startup. Use a new, empty
Supabase database for the first deployment.

### 2. Configure local secrets

Edit `HotelApi/.env` with the Supabase pooler connection and strong JWT/admin
credentials. The C# API loads this file during Development when started from
`HotelApi/`. `.env` is git-ignored. Generate a unique JWT key (at least 32
bytes) and choose a strong initial administrator password.

For local Cloudflare Worker development, edit `HotelApi/.dev.vars`; Wrangler
loads it automatically. These are local-only values. For Cloudflare deployment,
add the four values as Worker secrets with the `wrangler secret put` commands
below; `.dev.vars` is not uploaded automatically. Never commit real `.env` or
`.dev.vars` files.

### 3. Install and authenticate Wrangler

Install Node.js and Docker, then run from `HotelApi/`:

```sh
npm install
npx wrangler login
```

In the Cloudflare dashboard, ensure the account has the Workers Paid plan and
Workers/Containers are enabled.

### 4. Add deployment secrets and deploy

From `HotelApi/`, add each secret when prompted:

```sh
npx wrangler secret put SUPABASE_CONNECTION_STRING
npx wrangler secret put JWT_KEY
npx wrangler secret put SEED_ADMIN_EMAIL
npx wrangler secret put SEED_ADMIN_PASSWORD
```

Each command prompts for the secret value. Enter your Neon connection string,
JWT key, and admin credentials at the prompts; do not put secret values in
commands or this README. `SUPABASE_CONNECTION_STRING` is the current secret
name in the Worker, but it can hold your Neon connection string.

These are passed from the Worker to the API container at startup. Non-secret
settings (production environment, PostgreSQL provider, JWT issuer/audience,
admin display name) are in `wrangler.jsonc`.

Deploy the Worker and container image:

```sh
npm run deploy
```

Wrangler builds the API image with Docker and deploys the Worker/container.
The first request can take longer while Cloudflare provisions the container.
The container has outbound internet enabled for its Supabase connection and
sleeps after five minutes without requests.

After deployment, the Worker URL is shown by Wrangler and has the form
`https://hotels-api.<your-workers-subdomain>.workers.dev`. Verify:

```text
GET https://hotels-api.<your-workers-subdomain>.workers.dev/health
GET https://hotels-api.<your-workers-subdomain>.workers.dev/api/hotels
```

The checked-in [HotelApi Dockerfile](./HotelApi/Dockerfile) and
[Cloudflare Worker configuration](./HotelApi/wrangler.jsonc) are for the API.
The repository-root `Dockerfile` is for the frontend and should not be used for
this backend deployment.
