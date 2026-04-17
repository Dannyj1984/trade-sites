# Multi-Tenant Architecture Migration Roadmap

This document outlines the step-by-step progression to shift from a "one-folder-per-site" manual approach to a high-density, multi-tenant SaaS architecture using a shared .NET (Native AOT) backend and SSG Nuxt frontends hosted on a new Lightsail instance.

## Phase 1: The .NET Backend (The Core)
Before deploying any frontend sites, the backend must be updated to securely handle requests from multiple domains.

1. **Database Schema Update:** 
   Add a `TenantId` (e.g., a `Guid` or a `string` representing the client) to all client-specific tables in the database. 
2. **EF Core Global Query Filters:** 
   Enforce data isolation by applying `HasQueryFilter(x => x.TenantId == currentTenantId)` securely in your `DbContext`. This ensures no cross-tenant data leakage is possible.
3. **Tenant Resolution Middleware:** 
   Implement middleware that reads the incoming `HttpContext.Request.Host` (e.g., `clientA.com`) and resolves it to a specific `TenantId` for the duration of the request.
4. **Local Testing:** 
   Verify the API by striking `localhost:api/endpoints` with different simulated `Host` headers to ensure it returns the correct, isolated data sets.

## Phase 2: The Nuxt Frontend (Static Generation)
With the shared backend prepared, update the frontend templates to be deployed as lightweight static sites.

1. **Nuxt Config Update:** 
   Configure your Nuxt applications to output static files (`npx nuxt generate` / `ssr: false`).
2. **Dynamic API Base URL:** 
   Ensure your frontend fetch requests point dynamically to your single shared .NET API URL. The static files will be identical for every client, but the Vue app must know where to request its data.
3. **Dockerize:** 
   Create a minimalistic `Dockerfile` that copies the `/dist` output folder into an `nginx:alpine` image. This reduces memory usage from ~150MB (Node SSR) to ~5MB per client.

## Phase 3: Infrastructure & Deployment (Zero-Downtime Migration)
Provision new hardware and cut over traffic cleanly.

1. **Provision the New Server:** 
   Spin up the new Lightsail instance and install Docker.
2. **Deploy Nginx Proxy Manager (NPM):** 
   Set up NPM on the new instance to handle automated routing and SSL.
3. **Deploy the Shared Backend & Database:** 
   Launch the multitenant .NET API and the single shared database on the new server.
4. **Deploy the Tenant Frontends (Test Mode):** 
   Deploy the tiny Nuxt/Nginx static containers for the initial clients onto the new server alongside NPM. Test them via the server's public IP or local `hosts` file mocking.
5. **Configure NPM & DNS Cutover:** 
   Route the domains in the NPM GUI to the specific Nuxt containers on the new Docker network. Finally, update your DNS `A records` to point to the new Lightsail public IP.
6. **Decommission:**
   Once DNS has fully propagated and traffic on the new server is confirmed stable, safely shut down the old Lightsail instance.
