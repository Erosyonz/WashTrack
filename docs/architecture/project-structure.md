# WashTrack project structure

WashTrack uses a **vertical-slice layout**. Each feature keeps its UI, application contracts, infrastructure service, and database row models close together. The existing project boundaries remain in place so the solution and dependency direction stay familiar.

```text
WashTrack/
├── src/
│   ├── WashTrack.Web/
│   │   ├── Components/
│   │   │   ├── Features/
│   │   │   │   ├── Authentication/  # Sign in and registration pages
│   │   │   │   ├── Booking/         # Pickup booking page and form
│   │   │   │   ├── Orders/          # Customer orders, tracking, admin order queue
│   │   │   │   ├── Wallet/          # Wallet page and wallet card
│   │   │   │   ├── FabricCare/      # Fabric-care page and image upload
│   │   │   │   └── Admin/           # Admin dashboard, workload, slot capacity
│   │   │   ├── Shared/              # Shared layout and reusable app UI
│   │   │   ├── App.razor
│   │   │   ├── Routes.razor
│   │   │   └── _Imports.razor
│   │   ├── Styles/
│   │   ├── wwwroot/
│   │   └── Program.cs
│   ├── WashTrack.Application/
│   │   └── Features/                # Contracts and use-case DTOs by feature
│   ├── WashTrack.Domain/
│   │   ├── Features/                # Domain entities and enums by feature
│   │   └── Shared/                  # Shared domain types
│   └── WashTrack.Infrastructure/
│       └── Features/                # Supabase services and row models by feature
├── supabase/migrations/             # Database schema and triggers
├── docs/                            # Setup and architecture notes
└── WashTrack.sln
```

## Feature ownership

| Feature | Web UI | Application | Infrastructure | Domain |
|---|---|---|---|---|
| Authentication | Sign in, register | `IAuthService` | `SupabaseAuthService`, `ProfileRow` | `UserProfile`, `UserRole` |
| Booking | Pickup page and form | Catalog contracts | Catalog service, slot row | `TimeSlot`, service item |
| Orders | My orders, tracking, admin queue | Order and tracking contracts | Order/tracking service and rows | Orders and stage logs |
| Wallet | Wallet page and card | Wallet contract | Wallet service and rows | Wallet entities |
| Fabric care | Advisor page and upload | Fabric-care contract and guide | Fabric-care service | — |
| Admin | Dashboard and admin panels | Workload contract | Workload service and row | `ShopWorkload` |

## Naming conventions

- Pages use task names: `SignIn.razor`, `Register.razor`, `MyOrders.razor`, `BookPickup.razor`.
- Components describe what they display or do: `OrderStageStepper.razor`, `WalletCard.razor`.
- Supabase services use `Supabase` + feature + `Service` naming.
- Supabase database mappings end in `Row`, such as `ProfileRow` and `OrderRow`.
- Domain files contain one main entity or enum per file.
- Existing C# namespaces and public type names are retained to minimize code changes.
