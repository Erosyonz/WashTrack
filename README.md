# WashTrack

WashTrack is a Blazor Server laundry booking and order-tracking application backed by Supabase.

## Project organization

The solution is organized by vertical feature slices. Start in `src/WashTrack.Web/Components/Features/` for UI pages and components. Matching application contracts live in `src/WashTrack.Application/Features/`, Supabase services and row models live in `src/WashTrack.Infrastructure/Features/`, and domain entities live in `src/WashTrack.Domain/Features/`.

See [`docs/architecture/project-structure.md`](docs/architecture/project-structure.md) for the full map and [`docs/setup/local-development.md`](docs/setup/local-development.md) for setup.

## Main features

- Authentication: sign in and registration
- Booking: pickup scheduling and laundry service selection
- Orders: customer order history and stage tracking
- Wallet: balance and top-up history
- Fabric care: care-label photo upload and symbol guide
- Admin: workload, pickup capacity, and order queue management

## Supabase setup

1. Open the Supabase SQL Editor and run `supabase/migrations/001_init_washtrack.sql`.
2. Run `supabase/migrations/002_workload_queue_trigger.sql`.
3. In Supabase Authentication → Providers, disable email confirmation only if you want immediate account activation during local testing.
4. Set your project URL and publishable/anon key in `src/WashTrack.Web/appsettings.json` (`Supabase:Url`, `Supabase:Key`). Never put the `service_role` key in the application.
5. The `care-labels` private storage bucket and its policies are created by the initial migration; check Supabase Storage if you need to confirm it exists.
6. Register accounts through the app. To grant administrator access, use the Supabase SQL Editor with the intended administrator's email:

   ```sql
   update public.profiles
   set role = 'Admin'
   where email = 'you@example.com';
   ```

   Normal registrations should remain regular `User` accounts. Do not expose role selection in the public registration form.

## Run locally

1. Install the .NET 8 SDK and Node.js/npm.
2. From `src/WashTrack.Web`, run `npm install` and `npm run css:build`.
3. From the repository root, run:

   ```bash
   dotnet restore WashTrack.sln
   dotnet build WashTrack.sln
   dotnet run --project src/WashTrack.Web/WashTrack.Web.csproj
   ```

4. Open the local URL printed in the terminal.
