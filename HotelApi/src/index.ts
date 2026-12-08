import { DurableObject } from "cloudflare:workers";

interface Env {
  HOTEL_API: DurableObjectNamespace<HotelApiContainer>;
  ASPNETCORE_ENVIRONMENT: string;
  DATABASE_PROVIDER: string;
  JWT_ISSUER: string;
  JWT_AUDIENCE: string;
  SEED_ADMIN_NAME: string;
  SUPABASE_CONNECTION_STRING: string;
  JWT_KEY: string;
  SEED_ADMIN_EMAIL: string;
  SEED_ADMIN_PASSWORD: string;
}

const API_PORT = 8080;
const INACTIVITY_TIMEOUT_MS = 5 * 60 * 1000;

export class HotelApiContainer extends DurableObject<Env> {
  private starting: Promise<void> | undefined;

  constructor(ctx: DurableObjectState, env: Env) {
    super(ctx, env);
    if (ctx.container.running) {
      void ctx.blockConcurrencyWhile(() =>
        ctx.container.setInactivityTimeout(INACTIVITY_TIMEOUT_MS),
      );
    }
  }

  async fetch(request: Request): Promise<Response> {
    this.starting ??= this.startAndWaitForApi().finally(() => {
      this.starting = undefined;
    });
    await this.starting;

    const url = new URL(request.url);
    url.protocol = "http:";
    url.host = "container";
    const forwarded = new Request(url, request);
    forwarded.headers.delete("host");
    return this.ctx.container.getTcpPort(API_PORT).fetch(forwarded);
  }

  private async startAndWaitForApi(): Promise<void> {
    const container = this.ctx.container;
    if (!container.running) {
      container.start({
        image: container.images.base,
        instance: "basic",
        enableInternet: true,
        env: {
          ASPNETCORE_ENVIRONMENT: this.env.ASPNETCORE_ENVIRONMENT,
          Database__Provider: this.env.DATABASE_PROVIDER,
          ConnectionStrings__DefaultConnection: this.env.SUPABASE_CONNECTION_STRING,
          Jwt__Key: this.env.JWT_KEY,
          Jwt__Issuer: this.env.JWT_ISSUER,
          Jwt__Audience: this.env.JWT_AUDIENCE,
          SeedAdmin__Name: this.env.SEED_ADMIN_NAME,
          SeedAdmin__Email: this.env.SEED_ADMIN_EMAIL,
          SeedAdmin__Password: this.env.SEED_ADMIN_PASSWORD,
        },
      });
    }

    await container.setInactivityTimeout(INACTIVITY_TIMEOUT_MS);
    const port = container.getTcpPort(API_PORT);
    let lastError: unknown;

    for (let attempt = 0; attempt < 100; attempt++) {
      try {
        const response = await port.fetch("http://container/health", {
          signal: AbortSignal.timeout(1000),
        });
        await response.body?.cancel();
        if (!response.ok)
          throw new Error(`Health check returned ${response.status}`);
        return;
      } catch (error) {
        lastError = error;
        await scheduler.wait(200);
      }
    }

    throw new Error(`Hotel API did not become ready on port ${API_PORT}.`, {
      cause: lastError,
    });
  }
}

export default {
  fetch(request: Request, env: Env): Promise<Response> {
    return env.HOTEL_API.getByName("hotels-api").fetch(request);
  },
} satisfies ExportedHandler<Env>;
