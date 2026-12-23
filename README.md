<p align="center">
  <img src="MWRS/Resources/mwrs.png" alt="Mangalos Water Refilling Station logo" width="100"/>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/version-0.5.0-4169E1?style=flat-square" alt="version">
  <img src="https://img.shields.io/badge/status-complete-1A7F37?style=flat-square" alt="status">
  <img src="https://img.shields.io/badge/VB.NET-Windows_Forms-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="VB.NET">
  <img src="https://img.shields.io/badge/.NET_Framework-4.8.1-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET Framework">
  <img src="https://img.shields.io/badge/MariaDB-XAMPP-003545?style=flat-square&logo=mariadb&logoColor=white" alt="MariaDB">
</p>

<p align="center">
  <b>Download:</b>
  <a href="https://github.com/nncast/vb.net-water-refilling-station/releases/download/v0.5.0/MWRS-v0.5.0-Windows.zip">Windows v0.5.0 (.zip)</a> ·
  <a href="https://github.com/nncast/vb.net-water-refilling-station/archive/refs/tags/v0.5.0.zip">Source (.zip)</a> |
  <a href="https://github.com/nncast/vb.net-water-refilling-station/releases">All releases</a>
</p>

# Mangalos Water Refilling Station

**Mangalos Water Refilling Station** is a desktop-based **VB.NET** monitoring system designed to automate and monitor daily operations of a water refilling business.
The system centralizes **sales, inventory, customer debts, and delivery records**, replacing manual logs and spreadsheets with a structured digital solution.

> **Current version: v0.5.0**. Reports can be filtered, have a new layout, and need no ODBC data source. See [Releases](https://github.com/nncast/vb.net-water-refilling-station/releases) for what changed in each version.

<p align="center">
  <img src="assets/screenshots/login.png" width="400" alt="The login window"/>
  <img src="assets/screenshots/dashboard.png" width="400" alt="Admin dashboard with the monthly sales chart"/>
  <img src="assets/screenshots/sales.png" width="400" alt="A new order dated the day before"/>
  <img src="assets/screenshots/inventory.png" width="400" alt="Inventory with low stock marked"/>
  <img src="assets/screenshots/customers.png" width="400" alt="Customer records"/>
  <img src="assets/screenshots/report.png" width="400" alt="The Sales report with its filters"/>
  <img src="assets/screenshots/dialog-product.png" width="400" alt="The new product dialog"/>

</p>

## Features

**Administrator Functions**
- Manage user accounts and access roles
- View and manage customer records including barangay, purok, and outstanding balances
- Monitor sales, inventory levels, and delivery logs
- Generate basic summary reports for sales, inventory, and deliveries
- Maintain system data consistency and accuracy
- Dashboards that can be resized and maximised, with the lists taking the extra room

**Employee Functions**
- Secure login authentication
- Record sales transactions linked to customers
- Update inventory automatically based on sales
- Track customer payments and unpaid balances
- Process orders and record delivery or pick-up status using guided navigation

## System highlights

- Desktop-based POS and monitoring system
- Digital database for reliable storage and retrieval of records
- Clear transaction flow: **Sales → Orders → Delivery**
- Customer debt tracking with paid and pending status
- Separate address fields (Barangay and Purok) for accurate delivery records
- Role-based access for admin and employees
- Missing and wrong values are explained right under their field, and what you typed stays

## Development environment

| Category | Details |
| --- | --- |
| Language | Visual Basic .NET |
| UI | Windows Forms, with [Sash.UI](https://github.com/nncast/sash/tree/main/ui) fields and buttons |
| Framework | .NET Framework 4.8.1 |
| Database | MariaDB / MySQL (XAMPP or WAMP) — database `dbmwrs` |
| Driver | MySql.Data (MySQL Connector/NET) |
| IDE | Visual Studio 2012 or later |

## Requirements

| Tool | Download |
| --- | --- |
| Visual Studio 2012 or later | [visualstudio.microsoft.com](https://visualstudio.microsoft.com/downloads/) |
| .NET Framework 4.8.1 or later | [dotnet.microsoft.com](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481) |
| XAMPP or WAMP (for MySQL) | [XAMPP](https://www.apachefriends.org/index.html) · [WAMP](https://www.wampserver.com/en/) |
| MySQL client (SQLYog, phpMyAdmin, or MySQL Workbench) | [SQLYog](https://github.com/webyog/sqlyog-community/wiki/Downloads) |
| MySQL .NET Connector (`MySql.Data.dll`) | Included in `lib/` (from [Connector/NET](https://dev.mysql.com/downloads/connector/net/)) |
| Sash.UI (`Sash.UI.dll`) | Included in `lib/` (from [Sash](https://github.com/nncast/sash/releases)) |
| SAP Crystal Reports (only for the Report screen) | [SAP downloads](https://origin.softwaredownloads.sap.com/public/site/index.html) — 64-bit runtime to run, developer version for Visual Studio to build |

## Setup and run instructions

**Windows build (no Visual Studio needed)**

1. Download [`MWRS-v0.5.0-Windows.zip`](https://github.com/nncast/vb.net-water-refilling-station/releases/download/v0.5.0/MWRS-v0.5.0-Windows.zip) from the [v0.5.0 release](https://github.com/nncast/vb.net-water-refilling-station/releases/tag/v0.5.0) and extract it.
2. Start MySQL (XAMPP, WAMP, or another server) and import `database/dbmwrs.sql` from the extracted folder.
3. If your MySQL server, port, user or password differ from `localhost:3306` / `root` / no password, open `MWRS.exe.config` in Notepad and edit the `MwrsDb` connection string.
4. Run `MWRS.exe`.

**From source**

1. Clone the repository, or download the [source .zip](https://github.com/nncast/vb.net-water-refilling-station/archive/refs/tags/v0.5.0.zip).
   ```bash
   git clone https://github.com/nncast/vb.net-water-refilling-station.git
   ```
2. Start MySQL using XAMPP, WAMP, or another server stack.
3. Import `database/dbmwrs.sql` with SQLYog or another MySQL client, or from the CLI:
   ```bash
   mysql -u root -p < database/dbmwrs.sql
   ```
4. Open `MWRS.sln` in Visual Studio.
5. If your MySQL settings differ from the defaults, edit the `MwrsDb` connection string in `MWRS/App.config`. `MySql.Data.dll` ships in the repository's `lib` folder, so nothing else needs to be installed for the reference.
6. Build and run the project.

Sign in with `admin` / `admin`, then change the password under **Users** (at least 8 characters). Passwords are stored as salted hashes.

**Upgrading from v0.1.0?** Your existing database works as it is: each plain-text password is replaced by a hash the next time that user signs in.

### Reports (optional)

The **Report** screen makes a Sales report and an Inventory report that you can print or export. Sales can be filtered by
period or dates, customer, order type, payment and staff; inventory by category, stock level and status. Cancelled orders are left out.

It uses SAP Crystal Reports. Install the **SAP Crystal Reports runtime for .NET Framework, 64-bit**, version 13.0.4000 or later
(`CR Runtime 64-bit MSI`, from [SAP's download page](https://origin.softwaredownloads.sap.com/public/site/index.html), under
*SAP Crystal Reports, version for Visual Studio*; SAP asks for a free account). On 32-bit Windows the app needs the 32-bit runtime,
which SAP last released as SP39. The reports use the same `MwrsDb` connection as the rest of the app, so there is no ODBC data source
to set up. Without the runtime everything else works, and **Report** tells you what to install.

To build from source you also need *SAP Crystal Reports, developer version for Microsoft Visual Studio* from the same page.

---

*Mangalos Water Refilling Station · Monitoring System · 2025 · VB.NET · Windows Forms · .NET Framework 4.8.1 · MariaDB*
