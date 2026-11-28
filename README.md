# WashTrack setup
1. Supabase: open SQL Editor, run `001_init_washtrack.sql`, then `002_workload_queue_trigger.sql` (both in `supabase/migrations/`). (The `care-labels` private bucket and its policies are created by the same script; check Storage to confirm.)
2. Authentication > Providers: for quick testing, turn off "Confirm email".
3. Put your project URL and anon key in `src/WashTrack.Web/appsettings.json` (`Supabase:Url`, `Supabase:Key`). Never use the service_role key here.
4. The solution file `WashTrack.sln` is already included.
5. Tailwind: in `src/WashTrack.Web` run `npm install` then `npm run css:build`.
6. Sign up two accounts in the app. Make one an admin in the SQL Editor:
   `update public.profiles set role = 'Admin' where email = 'you@example.com';`
7. Re-run just the last `do $$ ... $$;` block of the migration to add sample orders for the customer account.
8. `dotnet run --project src/WashTrack.Web`
