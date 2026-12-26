# MCPSoftMaker store (WebServer)

A small commercial website that sells MCPSoftMaker. It is written in C# with
ASP.NET Core Razor Pages, runs on **Windows and Linux**, and is built to be
deployed on your own server.

It gives you:

- A **marketing landing page** with the product's selling points and a clear
  call to action.
- **Eleven languages** — the same languages as MCPSoftMaker (English, French,
  German, Italian, Spanish, Portuguese, Chinese, Japanese, Arabic — right to
  left —, Russian and Hindi). A picker sits at the top right of every page.
- **Accounts and a database**: to download the full version a visitor must
  **register and pay**. Every customer and order is stored in a SQLite
  database.
- A **demo / full** model: the demo is free; a paid order issues a **license
  key** that unlocks the full version.
- Payment by **card (Stripe)**, **PayPal** or **bank transfer (IBAN)** — you
  choose which to enable. The price is **$1**, paid once.
- **Legal notices** (no warranty, limitation of liability, license, payment,
  data, acceptance) shown on the site and accepted at registration.

## Run it locally

```bash
cd MCPSoftMaker/WebServer
dotnet run
```

With no payment account configured the store runs in **demo mode**: orders are
recorded and a license is issued without any real charge, so you can try the
whole flow.

## Configuration

Settings live under `Store` in `appsettings.json`. On a real server, set them
with environment variables (for example `Store__Stripe__SecretKey`) or an
`appsettings.Production.json` that you keep **off git** — `.gitignore` already
excludes it, together with the database and any secret file.

| Setting | Meaning |
| --- | --- |
| `Store:PriceCents` | Price in the currency's smallest unit. `100` = $1.00. |
| `Store:Currency` | ISO currency code, e.g. `usd`, `eur`, `chf`. |
| `Store:FullDownloadUrl` | Where a paid customer downloads the full version. |
| `Store:DemoDownloadUrl` | Where anyone downloads the free demo. |
| `Store:LegalVersion` | Version string of the legal terms a customer accepts. |
| `Store:DatabasePath` | SQLite file for customers and orders. |
| `Store:Stripe:SecretKey` | A Stripe secret key enables card payments (Stripe Checkout). |
| `Store:PayPal:BusinessEmail` | A PayPal business email enables PayPal. |
| `Store:PayPal:PayPalMe` | A PayPal.Me handle, used if no business email is set. |
| `Store:Bank:AccountHolder` / `Iban` / `Bic` / `BankName` | Your bank details; a non-empty IBAN enables bank transfer. |

The store accepts whichever methods are configured. With none, it stays in
demo mode. **No secret is ever committed**; the server supplies them.

### How each payment method works

- **Card (Stripe).** The store calls Stripe Checkout over HTTPS (no SDK is
  bundled) and sends the buyer to Stripe's hosted page. On return the order is
  marked paid and the license is shown. For production, confirm payment from a
  Stripe webhook rather than the return URL.
- **PayPal.** The buyer is sent to PayPal to pay your business account (or your
  PayPal.Me link) the fixed amount.
- **Bank transfer (IBAN).** The store shows your IBAN and a short payment
  reference. The order stays *pending* until you receive the transfer and
  activate it.

## Database

A SQLite database (`store.db` by default) holds two tables, created on first
run: `customers` (email, PBKDF2-hashed password, country, accepted legal
version) and `orders` (method, amount, status, license key, reference). It
holds real customer data, so it is excluded from git — **back it up on the
server**.

## Deploy on Windows

```powershell
cd MCPSoftMaker\WebServer
./publish-windows.ps1
```

Copy `dist\windows` to the server. Either create an **IIS** site whose physical
path is that folder (the included `web.config` wires up the ASP.NET Core
Module), or run `MCPSoftMakerStore.exe` as a service behind a reverse proxy.

## Deploy on Linux

```bash
cd MCPSoftMaker/WebServer
./publish-linux.sh
```

Copy `dist/linux` to `/opt/mcpsoftmaker-store`, install
`deploy/mcpsoftmaker-store.service` into systemd (it holds commented-out
`Environment=` lines for your accounts), and put `deploy/nginx.conf` in place as
an HTTPS reverse proxy.

## Project layout

- `Program.cs` — startup: localization, cookie sign-in, services.
- `Services/` — `Translations` and `Loc` (the eleven-language catalogue),
  `Database` (SQLite), `StoreOptions`, `PaymentGateway`.
- `Pages/` — Index (marketing), Register, Login, Account, Buy, Pending (bank),
  Success, Legal.
- `Resources/<culture>.json` — the site's text in each language.
- `deploy/` — the Linux systemd unit and nginx config.

## A note on legal text

The legal notices are sensible defaults for selling software: they state that
the software is provided "as is", that the author declines responsibility, and
that the buyer accepts the terms. They are not legal advice — have them checked
for your jurisdiction before you sell.
