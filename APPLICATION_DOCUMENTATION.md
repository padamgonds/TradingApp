# TradeDesk Application Documentation

## 1. Overview

TradeDesk is a basic trading platform built with ASP.NET Core Razor Pages, Entity Framework Core, SQLite, and ASP.NET Core Identity. The application supports user registration and login, role-based access for users and administrators, equity buy/sell orders, portfolio tracking, and a basic dashboard.

The project is located at:

```text
C:\Users\Siddharam\Documents\Trading App
```

## 2. Technology Stack

| Area | Technology |
| --- | --- |
| Web framework | ASP.NET Core Razor Pages |
| Target framework | .NET 9 |
| Database | SQLite |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| Authorization | Identity roles and policies |
| UI | Razor Pages, Bootstrap, custom CSS |

## 3. Main Features

### User Registration and Login

Users can register and log in using ASP.NET Core Identity. The scaffolded Identity UI is located under the `Areas/Identity` folder.

Registration confirmation is disabled for development so newly registered users can sign in immediately.

### Role-Based Access

The application supports two roles:

| Role | Description |
| --- | --- |
| User | Can access dashboard, place buy/sell orders, view portfolio, and view order history. |
| Admin | Can access all user features and the admin users page. |

Roles are seeded automatically during application startup.

### Default Admin Account

A default admin account is created automatically when the application starts:

```text
Email: admin@trading.local
Password: Admin@12345
```

### Equity Market List

The application seeds a small list of equities:

| Symbol | Company |
| --- | --- |
| AAPL | Apple Inc. |
| MSFT | Microsoft Corporation |
| GOOGL | Alphabet Inc. |
| AMZN | Amazon.com Inc. |
| TSLA | Tesla Inc. |
| NVDA | NVIDIA Corporation |

Each equity has a fixed `LastPrice` value stored in the database.

### Buy and Sell Orders

Authenticated users can place buy and sell market orders.

Buy orders:

- Add a new portfolio holding if the user does not already own the equity.
- Increase the quantity if the user already owns the equity.
- Recalculate the average cost.

Sell orders:

- Validate that the user owns enough shares.
- Reduce the holding quantity.
- Remove the holding if the remaining quantity becomes zero.

### Portfolio Management

Users can view their current holdings, including:

- Symbol
- Company name
- Quantity
- Average cost
- Last price
- Market value
- Unrealized profit or loss

### Order History

Users can view their filled orders, including:

- Date
- Symbol
- Side
- Quantity
- Price
- Notional value

### Admin User View

Admins can view registered users and their assigned roles.

## 4. Project Structure

```text
Trading App
|-- Areas
|   `-- Identity
|-- Data
|   |-- ApplicationDbContext.cs
|   |-- SeedData.cs
|   `-- Migrations
|-- Models
|   |-- Equity.cs
|   |-- OrderSide.cs
|   |-- PortfolioHolding.cs
|   `-- TradeOrder.cs
|-- Pages
|   |-- Admin
|   |-- Trading
|   |-- Shared
|   |-- Index.cshtml
|   `-- Privacy.cshtml
|-- Services
|   `-- TradingService.cs
|-- wwwroot
|   |-- css
|   |-- js
|   `-- lib
|-- Program.cs
|-- Trading App.csproj
|-- Trading App.sln
|-- appsettings.json
`-- APPLICATION_DOCUMENTATION.md
```

## 5. Important Files

### Program.cs

Configures the application services and middleware.

Main responsibilities:

- Registers `ApplicationDbContext`.
- Configures SQLite.
- Registers ASP.NET Core Identity.
- Enables Identity roles.
- Registers `TradingService`.
- Adds role-based authorization policy for admins.
- Protects `/Trading` pages for authenticated users.
- Protects `/Admin` pages for admin users only.
- Runs database migration and seed logic at startup.

### Data/ApplicationDbContext.cs

The Entity Framework database context.

It includes:

- ASP.NET Core Identity tables.
- `Equities`
- `PortfolioHoldings`
- `TradeOrders`

It also configures:

- Unique equity symbols.
- Unique portfolio holding per user and equity.
- Seeded equity data.

### Data/SeedData.cs

Runs during startup and ensures:

- Database migrations are applied.
- `Admin` and `User` roles exist.
- Default admin account exists.
- Default admin account is assigned the `Admin` role.

### Services/TradingService.cs

Contains the main trading business logic.

Main method:

```csharp
PlaceOrderAsync(string userId, int equityId, OrderSide side, int quantity)
```

This method:

- Validates the quantity.
- Loads the selected equity.
- Starts a database transaction.
- Updates portfolio holdings.
- Creates a trade order.
- Saves changes.

## 6. Data Models

### Equity

Represents a tradable stock or equity.

| Property | Description |
| --- | --- |
| Id | Primary key |
| Symbol | Stock symbol |
| Name | Company name |
| LastPrice | Current listed price |

### TradeOrder

Represents a completed buy or sell order.

| Property | Description |
| --- | --- |
| Id | Primary key |
| UserId | Identity user ID |
| EquityId | Selected equity |
| Side | Buy or Sell |
| Quantity | Number of shares |
| Price | Executed price |
| PlacedAtUtc | Order date/time in UTC |

### PortfolioHolding

Represents the shares owned by a user.

| Property | Description |
| --- | --- |
| Id | Primary key |
| UserId | Identity user ID |
| EquityId | Owned equity |
| Quantity | Number of shares owned |
| AverageCost | Average purchase price |

### OrderSide

Enum used to identify whether an order is a buy or sell order.

```csharp
public enum OrderSide
{
    Buy = 1,
    Sell = 2
}
```

## 7. Razor Pages

### Home Page

Path:

```text
Pages/Index.cshtml
```

Purpose:

- Introduces the application.
- Provides links to dashboard and registration.

### Dashboard

Path:

```text
Pages/Trading/Dashboard.cshtml
```

Purpose:

- Displays portfolio value.
- Displays holding count.
- Displays order count.
- Shows available equities.
- Shows recent orders.

Authorization:

```text
Authenticated users only
```

### Place Order

Path:

```text
Pages/Trading/Order.cshtml
```

Purpose:

- Allows users to place buy or sell orders.
- Uses a dropdown for equity selection.
- Uses a dropdown for order side.
- Accepts quantity input.

Authorization:

```text
Authenticated users only
```

### Portfolio

Path:

```text
Pages/Trading/Portfolio.cshtml
```

Purpose:

- Shows current holdings.
- Calculates market value.
- Calculates unrealized profit or loss.

Authorization:

```text
Authenticated users only
```

### Orders

Path:

```text
Pages/Trading/Orders.cshtml
```

Purpose:

- Shows completed order history for the logged-in user.

Authorization:

```text
Authenticated users only
```

### Admin Users

Path:

```text
Pages/Admin/Users.cshtml
```

Purpose:

- Shows registered users.
- Shows assigned roles.
- Shows email confirmation status.

Authorization:

```text
Admin role only
```

## 8. Database

The application uses SQLite.

Connection string:

```json
"DefaultConnection": "DataSource=app.db;Cache=Shared"
```

The database file is created as:

```text
app.db
```

The database contains both Identity tables and trading tables.

Important tables:

| Table | Description |
| --- | --- |
| AspNetUsers | Identity users |
| AspNetRoles | Identity roles |
| AspNetUserRoles | User-role mapping |
| Equities | Tradable equities |
| PortfolioHoldings | User holdings |
| TradeOrders | Completed orders |

## 9. Application Flow

### Registration Flow

1. User opens the registration page.
2. User enters email and password.
3. Identity creates a new account.
4. User can log in immediately.
5. User can access the trading dashboard.

### Buy Order Flow

1. User opens the order page.
2. User selects an equity.
3. User selects `Buy`.
4. User enters quantity.
5. Application creates a trade order.
6. Application creates or updates the portfolio holding.
7. Dashboard and portfolio values update.

### Sell Order Flow

1. User opens the order page.
2. User selects an equity.
3. User selects `Sell`.
4. User enters quantity.
5. Application checks whether the user has enough shares.
6. If shares are available, the holding quantity is reduced.
7. If quantity becomes zero, the holding is removed.
8. A sell order is recorded.

### Admin Flow

1. Admin logs in using the default admin account.
2. Admin opens the Admin page.
3. Admin views registered users and roles.

## 10. How to Run the Application

Open PowerShell and go to the project folder:

```powershell
cd "C:\Users\Siddharam\Documents\Trading App"
```

Restore packages:

```powershell
dotnet restore
```

Build the solution:

```powershell
dotnet build "Trading App.sln"
```

Run the application:

```powershell
dotnet run
```

Or run on a specific local URL:

```powershell
dotnet run --urls http://localhost:5057
```

Then open:

```text
http://localhost:5057
```

## 11. Validation Rules

### Order Quantity

The order quantity must be between `1` and `1,000,000`.

### Equity

An order must use a valid equity from the database.

### Sell Orders

Users cannot sell more shares than they own.

## 12. Security

Security features included:

- ASP.NET Core Identity authentication.
- Password hashing handled by Identity.
- Protected trading pages.
- Admin-only authorization policy.
- User-specific portfolio and order data.

Current development simplifications:

- Email confirmation is disabled.
- Equity prices are static.
- Orders are filled immediately.
- No cash balance validation is implemented.

## 13. Known Limitations

This is a basic educational trading platform. It does not include:

- Real-time market prices.
- Cash balances.
- Deposits or withdrawals.
- Pending orders.
- Order matching engine.
- Broker integration.
- Payment integration.
- Two-factor authentication.
- Full admin user management.
- Audit logging.

## 14. Suggested Future Enhancements

Recommended future improvements:

- Add cash balance and buying-power validation.
- Add live or mock market price updates.
- Add pending, cancelled, and rejected order statuses.
- Add admin controls to create and update equities.
- Add charts for portfolio value.
- Add transaction history export.
- Add user profile management.
- Add test project with unit and integration tests.
- Add API endpoints for mobile or SPA clients.
- Add stronger production configuration.

## 15. Build Verification

The solution was verified with:

```powershell
dotnet build "Trading App.sln"
```

Expected result:

```text
Build succeeded.
0 Warning(s)
0 Error(s)
```

