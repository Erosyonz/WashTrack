# WashTrack

A web-based laundry management and booking system built with **ASP.NET Core (.NET 8), Blazor, C#, Tailwind CSS, and Supabase**. WashTrack allows customers to book laundry services, upload QR Ph payment receipts, monitor order progress, and choose between delivery and shop pickup. Administrators can manage orders, verify payments, and monitor laundry processing.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [System Architecture](#system-architecture)
- [Order and Payment Workflow](#order-and-payment-workflow)
- [Pricing and Fees](#pricing-and-fees)
- [Project Structure](#project-structure)
- [Requirements](#requirements)
- [Installation and Setup](#installation-and-setup)
- [Supabase Configuration](#supabase-configuration)
- [Running the Application](#running-the-application)
- [User Roles](#user-roles)
- [Important Notes](#important-notes)

---

## Overview

WashTrack is designed to simplify laundry shop operations by providing an online platform for customers and administrators.

Customers can book Wash & Fold services, provide pickup addresses, select fulfillment options, choose payment methods, and track their orders.

Administrators can monitor incoming orders, verify uploaded QR Ph payment screenshots, update laundry processing stages, and record cash-on-delivery collections.

The system also includes a workload-based completion estimator that considers laundry weight and current shop workload when estimating order readiness.

## Features

### Customer Features

- **Customer Authentication** – Access the system through authenticated customer accounts.
- **Laundry Booking** – Book Wash & Fold services by specifying the laundry quantity in kilograms.
- **Pickup Address** – Enter a complete pickup address or use the saved profile address.
- **Special Instructions** – Provide landmarks or additional pickup instructions.
- **Fulfillment Options**
  - Delivery to the customer's address.
  - Shop pickup within the three-day pickup window.
- **Payment Methods**
  - Cash on Delivery (COD).
  - QR Ph payment using GCash, Maya, or participating banks and e-wallets.
- **Payment Screenshot Upload** – Upload a JPG, PNG, or WEBP payment receipt, with a maximum file size of 5 MB.
- **Payment Screenshot Preview** – Preview and remove the selected screenshot before placing an order.
- **Order Summary** – Review service costs, additional fees, fulfillment option, payment method, and total amount.
- **Order Tracking** – Monitor the progress of laundry orders.
- **Completion Estimation** – View estimated completion based on laundry weight and shop workload.

### Administrator Features

- **Order Monitoring** – View and monitor customer orders.
- **Order Stage Management** – Advance orders through their laundry processing stages.
- **QR Ph Payment Verification** – View uploaded payment screenshots and manually verify customer payments.
- **COD Collection** – Mark eligible COD payments as collected.
- **Fulfillment Monitoring** – Distinguish between delivery and shop pickup orders.
- **Pickup Deadline Monitoring** – Monitor the three-day pickup window and applicable overdue penalties.
- **Staff Notes** – Record notes when advancing an order to its next processing stage.
- **Fabric Care Management** – Access the fabric care administration area.

---

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 8 | Application framework |
| ASP.NET Core | Web application hosting |
| Blazor | Interactive user interface |
| Razor Components | UI components and pages |
| Tailwind CSS | Responsive styling |
| JavaScript | Frontend support |
| Supabase | Backend services and database |
| PostgreSQL | Relational database |
| Supabase Auth | Authentication |
| Supabase Storage | Payment screenshot storage |
| npm | Frontend package management |

---

## System Architecture

WashTrack follows a layered architecture that separates business rules, application logic, infrastructure operations, and the user interface.

### Architecture Layers

**1. WashTrack.Domain**

Contains the core entities, enums, and business-related models.

Examples:
- Laundry orders
- Payment methods
- Payment statuses
- Order stages
- Laundry service entities

**2. WashTrack.Application**

Contains application interfaces, request models, DTOs, and application-level rules.

Examples:
- `IOrderService`
- `ICatalogService`
- `ITrackingService`
- `IWorkloadEstimatorService`
- `IAuthService`
- `CreateOrderRequest`

**3. WashTrack.Infrastructure**

Handles external services and data access.

Responsibilities include:
- Supabase integration
- Database operations
- Authentication integration
- File storage
- Order creation and retrieval
- Payment verification
- Order tracking operations

**4. WashTrack.Web**

Contains the Blazor web interface, Razor components, layouts, pages, and frontend assets.

---

## Order and Payment Workflow

### Customer Order Workflow

1. The customer signs in.
2. The customer enters a pickup address.
3. The customer selects Delivery or Shop Pickup.
4. The customer selects the Wash & Fold quantity.
5. The system calculates the service amount and additional fees.
6. The system estimates the completion time using current shop workload.
7. The customer selects a payment method.
8. If QR Ph is selected, the customer scans the payment QR code and uploads a payment screenshot.
9. The customer reviews the order summary.
10. The customer places the order.
11. The order becomes available for monitoring by the administrator.

### QR Ph Payment Workflow

1. The customer selects QR Ph.
2. The customer scans the shop's QR Ph payment code.
3. The customer uploads a payment screenshot.
4. The customer can preview or remove the screenshot before submitting.
5. The uploaded screenshot is stored through Supabase Storage.
6. The order remains pending until the administrator verifies the payment.
7. The administrator opens the uploaded screenshot and checks the payment.
8. Once verified, the payment status changes to `Paid`.

**Important:** Payment verification and laundry order completion are separate operations. Verifying a payment does not automatically mark the laundry order as completed.

### COD Payment Workflow

- Delivery orders can be paid through Cash on Delivery.
- Shop pickup orders can be paid when collected.
- Administrators can record eligible COD collections through the order monitoring interface.

---

## Pricing and Fees

| Item | Amount |
|---|---:|
| Wash & Fold | Based on configured service price per kilogram |
| Detergent + Fabric Conditioner | ₱25.00 per order |
| Delivery Fee | ₱75.00 |
| Shop Pickup | No delivery fee |
| Late Shop Pickup Penalty | ₱100.00 per 24 hours after the three-day pickup window |

### Shop Pickup Policy

Customers who select Shop Pickup have three days to collect their laundry after the order is marked Ready.

After the three-day free pickup period, a ₱100.00 penalty applies for every additional 24-hour period until the order is collected.

---

## Project Structure

The solution is organized into four main projects:

```text
WashTrack/
│
├── WashTrack.sln
│
├── src/
│   │
│   ├── WashTrack.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── ...
│   │
│   ├── WashTrack.Application/
│   │   ├── Interfaces/
│   │   ├── DTOs/
│   │   ├── Requests/
│   │   └── ...
│   │
│   ├── WashTrack.Infrastructure/
│   │   ├── Services/
│   │   ├── Supabase/
│   │   └── ...
│   │
│   └── WashTrack.Web/
│       ├── Components/
│       ├── Features/
│       ├── Layout/
│       ├── Styles/
│       │   └── app.css
│       ├── wwwroot/
│       │   ├── css/
│       │   │   └── app.min.css
│       │   └── images/
│       ├── appsettings.json
│       ├── package.json
│       └── WashTrack.Web.csproj
│
├── supabase/
│   └── migrations/
│
└── README.md
```

*Note: This is the architectural overview. Individual folders and filenames may differ from the current repository.*

---

## Requirements

Before running the project, install:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js and npm](https://nodejs.org/)
- [Git](https://git-scm.com/)
- A Supabase project
- Visual Studio or Visual Studio Code with C# development support

---

## Installation and Setup

### 1. Clone the Repository

```bash
git clone YOUR_REPOSITORY_URL
```

Navigate to the project directory:

```bash
cd WashTrack
```

### 2. Restore .NET Dependencies

Run this command from the solution root:

```bash
dotnet restore WashTrack.sln
```

### 3. Configure Supabase

Open:

```text
src/WashTrack.Web/appsettings.json
```

Configure your Supabase connection using the expected configuration keys:

```json
{
  "Supabase": {
    "Url": "YOUR_SUPABASE_PROJECT_URL",
    "PublishableKey": "YOUR_SUPABASE_PUBLISHABLE_KEY"
  }
}
```

Use the configuration property names expected by your application's `Program.cs`.

Never commit private credentials or a Supabase service-role key to the repository.

### 4. Apply Database Migrations

Open the Supabase SQL Editor.

Run the SQL migration files from:

```text
supabase/migrations/
```

Apply the migrations in their intended numerical order.

Make sure the database schema, required functions, and access policies are configured before testing the application.

### 5. Install Frontend Dependencies

Navigate to the web project:

```bash
cd src/WashTrack.Web
```

Install npm dependencies:

```bash
npm install
```

### 6. Build Tailwind CSS

Generate the application's compiled CSS:

```bash
npm run css:build
```

To automatically rebuild CSS while developing:

```bash
npm run css:watch
```

---

## Running the Application

From the solution root, build the solution:

```bash
dotnet build WashTrack.sln
```

Navigate to the web project:

```bash
cd src/WashTrack.Web
```

Start the application:

```bash
dotnet watch
```

Open the local URL displayed in your terminal.

For development, keep the Tailwind CSS watcher running in a separate terminal if you are changing styles.

---

## User Roles

### Customer

Customers can:
- Access customer booking features.
- Submit laundry orders.
- Upload QR Ph payment screenshots.
- View order summaries.
- Track their laundry orders.

### Administrator

Administrators can:
- Monitor all customer orders.
- Verify QR Ph payments.
- Advance laundry processing stages.
- Record COD payment collections.
- Monitor pickup deadlines and penalties.
- Access administrative management pages.

---

## Important Notes

- QR Ph payments require an uploaded payment screenshot.
- Payment verification is performed manually by an administrator.
- A payment marked as `Paid` does not automatically mean the laundry order is `Completed`.
- The application uses Supabase for database operations, authentication, and payment screenshot storage.
- Supabase Row Level Security (RLS) policies must protect customer information and restrict administrative operations to authorized users.
- Do not expose service-role credentials in frontend code or public repositories.
- The completion estimator uses the available shop workload information and selected laundry quantity.
- The delivery fee and detergent/conditioner fee are included in the order total.

---

## Development Commands

| Command | Description |
|---|---|
| `dotnet restore WashTrack.sln` | Restore .NET dependencies |
| `dotnet build WashTrack.sln` | Build the complete solution |
| `dotnet watch` | Run the web application with development monitoring |
| `npm install` | Install frontend dependencies |
| `npm run css:build` | Compile Tailwind CSS |
| `npm run css:watch` | Watch and rebuild CSS changes |

---

## Project

**WashTrack – Laundry Booking and Management System**

Built with ASP.NET Core, Blazor, C#, Tailwind CSS, and Supabase.
