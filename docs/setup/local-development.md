# Local development

1. Install the .NET 8 SDK and Node.js (npm).
2. Open `WashTrack.sln` in Visual Studio or open the repository root in VS Code.
3. Set `Supabase:Url` and `Supabase:Key` in `src/WashTrack.Web/appsettings.json`. Use the project's publishable/anon key, never a service-role key.
4. Apply the SQL files in `supabase/migrations/` to the Supabase project in numeric order.
5. From `src/WashTrack.Web`, run `npm install` and `npm run css:build`.
6. From the repository root, run `dotnet restore WashTrack.sln` and `dotnet build WashTrack.sln`.
7. Start the app with `dotnet run --project src/WashTrack.Web/WashTrack.Web.csproj`.
