# Admin responsive code — one file per commit, every 30 minutes

The working project already contains the **final** responsive code. This folder
contains one file per commit so you can commit **one file every half hour** in
this order.

> **Order matters:** commit `07-SiteResponsive.css` before the master pages that
> link to it (`08`, `09`).

## Schedule

| Time | Commit | File in project | What this file adds | Commit message |
| --- | --- | --- | --- | --- |
| 00:00 | 1 | `Content/Dashboard.css` | Shared foundation: wide tables scroll sideways, flex/grid children can shrink, tablet table min-width | `fix(admin): make shared tables and layout responsive` |
| 00:30 | 2 | `Content/AdminResponsive.css` *(new)* | Phone/tablet rules: wrapping buttons, full-width search, stacked report dates, stacked headers, text wrapping, pager and detail-card fixes | `feat(admin): add phone and tablet responsive layout rules` |
| 01:00 | 3 | `Master/DashboardMaster.master` | Loads `AdminResponsive.css` after `Dashboard.css` for every Admin page | `chore(admin): load responsive stylesheet in master page` |
| 01:30 | 4 | `Scripts/Dashboard.js` | Admin Dashboard top-bar hamburger opens the mobile sidebar drawer | `fix(admin): wire dashboard topbar toggle to mobile drawer` |
| 02:00 | 5 | `Admin/AddVariant.aspx` | Unit-conversion table gets the `variant-grid` class so it scrolls on phones | `fix(admin): make variant matrix scroll on phones` |
| 02:30 | 6 | `Account/CreateAdmin.aspx` | Adds viewport meta tag so the admin setup page scales on phones | `fix(admin): add viewport meta to create-admin page` |

Each numbered folder holds the exact file for that commit. Copy it to the
matching project path (it is already there), stage **that one file only**, and
commit.

## Commit commands (git example)

```bash
# 00:00
git add Content/Dashboard.css
git commit -m "fix(admin): make shared tables and layout responsive"

# 00:30
git add Content/AdminResponsive.css
git commit -m "feat(admin): add phone and tablet responsive layout rules"

# 01:00
git add Master/DashboardMaster.master
git commit -m "chore(admin): load responsive stylesheet in master page"

# 01:30
git add Scripts/Dashboard.js
git commit -m "fix(admin): wire dashboard topbar toggle to mobile drawer"

# 02:00
git add Admin/AddVariant.aspx
git commit -m "fix(admin): make variant matrix scroll on phones"

# 02:30
git add Account/CreateAdmin.aspx
git commit -m "fix(admin): add viewport meta to create-admin page"
```

This project folder is not currently a git repo, so if you use another version
control system, stage the same **single file** listed in each row.

## More commits — site-wide responsive + fixes (7–22)

Continue in this order. Commits 7–14 were prepared earlier; 15–18 are runtime
fixes; 19–22 are the newest audit fixes.

| Commit | File in project | What it fixes | Commit message |
| --- | --- | --- | --- |
| 7 | `Content/SiteResponsive.css` *(new)* | Site-wide phone/tablet overrides | `feat(site): add site-wide responsive overrides` |
| 8 | `Master/DashboardMaster.master` | Links `SiteResponsive.css` for Dealer + Change Password | `chore(site): load responsive overrides in dashboard master` |
| 9 | `Master/SalesmanMaster.master` | Links `SiteResponsive.css`; narrows the tablet drawer | `chore(site): load responsive overrides in salesman master` |
| 10 | `Salesman/Bill.aspx` | Wraps totals table; links responsive CSS | `fix(salesman): make bill totals and layout responsive` |
| 11 | `Account/Login.aspx` | `login.css` → `Login.css`; links responsive CSS | `fix(account): fix login stylesheet casing and responsive link` |
| 12 | `Account/ForgotPassword.aspx` | Links responsive CSS for steps and long emails | `fix(account): make forgot-password flow responsive` |
| 13 | `Dealer/SalesmanDetails.aspx` | Repairs invalid `@@media` | `fix(dealer): repair broken media query on salesman details` |
| 14 | `Salesman/VehicleStock.aspx` | Corrects master-page filename casing | `fix(salesman): correct master page filename casing` |
| 15 | `SQL/CreateCollectionsTable.sql` | Idempotent script with `GO` batches | `fix(db): repair collections creation script` |
| 16 | `Dealer/Dashboard.aspx.cs` | Removes dead `lblTodayDispatched` assignment | `fix(dealer): drop dead dispatched label assignment` |
| 17 | `Dealer/Dashboard.aspx.designer.cs` | Removes stale designer field | `chore(dealer): remove stale designer field` |
| 18 | `BWDMS.csproj` | Includes both new responsive CSS files | `chore: include new stylesheets in project` |
| 19 | `Admin/AddDealerStock.aspx` | Wraps the stock-entry table in `.table-responsive` | `fix(admin): make dealer-stock entry table scroll on phones` |
| 20 | `Salesman/Orders.aspx` | Aligns card-layout breakpoint with shared CSS (`767.98px`) | `fix(salesman): align orders mobile breakpoint` |
| 21 | `Salesman/CreateOrder.aspx` | Aligns mobile breakpoint with shared CSS | `fix(salesman): align create-order mobile breakpoint` |
| 22 | `Dealer/Shops.aspx.cs` | Scopes village filter through dealer routes (fixes `Invalid column name 'DealerId'`) | `fix(dealer): scope village filter via dealer routes` |

Commits 2 and 7 have been updated in place with the latest audit fixes, so if
you have not committed them yet, use the copies in folders `02` and `07`.

```bash
git add Content/SiteResponsive.css && git commit -m "feat(site): add site-wide responsive overrides"
git add Master/DashboardMaster.master && git commit -m "chore(site): load responsive overrides in dashboard master"
git add Master/SalesmanMaster.master && git commit -m "chore(site): load responsive overrides in salesman master"
git add Salesman/Bill.aspx && git commit -m "fix(salesman): make bill totals and layout responsive"
git add Account/Login.aspx && git commit -m "fix(account): fix login stylesheet casing and responsive link"
git add Account/ForgotPassword.aspx && git commit -m "fix(account): make forgot-password flow responsive"
git add Dealer/SalesmanDetails.aspx && git commit -m "fix(dealer): repair broken media query on salesman details"
git add Salesman/VehicleStock.aspx && git commit -m "fix(salesman): correct master page filename casing"
git add SQL/CreateCollectionsTable.sql && git commit -m "fix(db): repair collections creation script"
git add Dealer/Dashboard.aspx.cs && git commit -m "fix(dealer): drop dead dispatched label assignment"
git add Dealer/Dashboard.aspx.designer.cs && git commit -m "chore(dealer): remove stale designer field"
git add BWDMS.csproj && git commit -m "chore: include new stylesheets in project"
git add Admin/AddDealerStock.aspx && git commit -m "fix(admin): make dealer-stock entry table scroll on phones"
git add Salesman/Orders.aspx && git commit -m "fix(salesman): align orders mobile breakpoint"
git add Salesman/CreateOrder.aspx && git commit -m "fix(salesman): align create-order mobile breakpoint"
git add Dealer/Shops.aspx.cs && git commit -m "fix(dealer): scope village filter via dealer routes"
```

## Quick check

Open pages at about 375px wide:

- No horizontal page scrollbar; wide tables scroll inside their card.
- Fixed two-column detail layouts stack into one column.
- Header buttons, filters and action groups wrap.
- Sidebar opens from the hamburger and closes via the backdrop / Esc.

Desktop layout is unchanged.


## Documentation pass — commits 23 to 81 (59 commits)

These add a class-level XML summary to one C# file each. No behaviour changes.

| Commit | File in project | Commit message |
| --- | --- | --- |
| 23 | `Account\ChangePassword.aspx.cs` | `docs(account): document ChangePassword class responsibility` |
| 24 | `Account\CreateAdmin.aspx.cs` | `docs(account): document CreateAdmin class responsibility` |
| 25 | `Account\ForgotPassword.aspx.cs` | `docs(account): document ForgotPassword class responsibility` |
| 26 | `Account\Login.aspx.cs` | `docs(account): document Login class responsibility` |
| 27 | `Admin\AddCategory.aspx.cs` | `docs(admin): document AddCategory class responsibility` |
| 28 | `Admin\AddDealer.aspx.cs` | `docs(admin): document AddDealer class responsibility` |
| 29 | `Admin\AddProduct.aspx.cs` | `docs(admin): document AddProduct class responsibility` |
| 30 | `Admin\AddUser.aspx.cs` | `docs(admin): document AddUser class responsibility` |
| 31 | `Admin\Categories.aspx.cs` | `docs(admin): document Categories class responsibility` |
| 32 | `Admin\Dashboard.aspx.cs` | `docs(admin): document Dashboard class responsibility` |
| 33 | `Admin\DealerDetails.aspx.cs` | `docs(admin): document DealerDetails class responsibility` |
| 34 | `Admin\Dealers.aspx.cs` | `docs(admin): document Dealers class responsibility` |
| 35 | `Admin\Orders.aspx.cs` | `docs(admin): document Orders class responsibility` |
| 36 | `Admin\Products.aspx.cs` | `docs(admin): document Products class responsibility` |
| 37 | `Admin\ProductVariants.aspx.cs` | `docs(admin): document ProductVariants class responsibility` |
| 38 | `Admin\Reports.aspx.cs` | `docs(admin): document Reports class responsibility` |
| 39 | `Admin\Users.aspx.cs` | `docs(admin): document Users class responsibility` |
| 40 | `Data\AppAuth.cs` | `docs(data): document AppAuth class responsibility` |
| 41 | `Data\DatabaseHelper.cs` | `docs(data): document DatabaseHelper class responsibility` |
| 42 | `Data\InventoryPdfParser.cs` | `docs(data): document InventoryPdfRow class responsibility` |
| 43 | `Data\PasswordHelper.cs` | `docs(data): document PasswordHelper class responsibility` |
| 44 | `Data\RouteScheduleSync.cs` | `docs(data): document RouteScheduleSync class responsibility` |
| 45 | `Dealer\AddCompanyReceipt.aspx.cs` | `docs(dealer): document AddCompanyReceipt class responsibility` |
| 46 | `Dealer\AddDispatch.aspx.cs` | `docs(dealer): document AddDispatch class responsibility` |
| 47 | `Dealer\AddInventory.aspx.cs` | `docs(dealer): document AddInventory class responsibility` |
| 48 | `Dealer\AddOrder.aspx.cs` | `docs(dealer): document AddOrder class responsibility` |
| 49 | `Dealer\AddReconciliation.aspx.cs` | `docs(dealer): document AddReconciliation class responsibility` |
| 50 | `Dealer\AddReturn.aspx.cs` | `docs(dealer): document AddReturn class responsibility` |
| 51 | `Dealer\AddRoute.aspx.cs` | `docs(dealer): document AddRoute class responsibility` |
| 52 | `Dealer\AddSalesman.aspx.cs` | `docs(dealer): document AddSalesman class responsibility` |
| 53 | `Dealer\AddShop.aspx.cs` | `docs(dealer): document AddShop class responsibility` |
| 54 | `Dealer\AddVehicle.aspx.cs` | `docs(dealer): document AddVehicle class responsibility` |
| 55 | `Dealer\AddVillage.aspx.cs` | `docs(dealer): document AddVillage class responsibility` |
| 56 | `Dealer\AddWeeklyRoutePlan.aspx.cs` | `docs(dealer): document AddWeeklyRoutePlan class responsibility` |
| 57 | `Dealer\CompanyReceipts.aspx.cs` | `docs(dealer): document CompanyReceipts class responsibility` |
| 58 | `Dealer\DailyClosing.aspx.cs` | `docs(dealer): document DailyClosing class responsibility` |
| 59 | `Dealer\DispatchDetails.aspx.cs` | `docs(dealer): document DispatchDetails class responsibility` |
| 60 | `Dealer\Dispatches.aspx.cs` | `docs(dealer): document Dispatches class responsibility` |
| 61 | `Dealer\Inventory.aspx.cs` | `docs(dealer): document Inventory class responsibility` |
| 62 | `Dealer\OrderDetails.aspx.cs` | `docs(dealer): document OrderDetails class responsibility` |
| 63 | `Dealer\Orders.aspx.cs` | `docs(dealer): document Orders class responsibility` |
| 64 | `Dealer\Reconciliations.aspx.cs` | `docs(dealer): document Reconciliations class responsibility` |
| 65 | `Dealer\Reports.aspx.cs` | `docs(dealer): document Reports class responsibility` |
| 66 | `Dealer\Returns.aspx.cs` | `docs(dealer): document Returns class responsibility` |
| 67 | `Dealer\RouteDetails.aspx.cs` | `docs(dealer): document RouteDetails class responsibility` |
| 68 | `Dealer\RouteHistory.aspx.cs` | `docs(dealer): document RouteHistory class responsibility` |
| 69 | `Dealer\Routes.aspx.cs` | `docs(dealer): document Routes class responsibility` |
| 70 | `Dealer\RouteVillageAssignment.aspx.cs` | `docs(dealer): document RouteVillageAssignment class responsibility` |
| 71 | `Dealer\SalesmanDetails.aspx.cs` | `docs(dealer): document SalesmanDetails class responsibility` |
| 72 | `Dealer\Salesmen.aspx.cs` | `docs(dealer): document Salesmen class responsibility` |
| 73 | `Dealer\ShopDetails.aspx.cs` | `docs(dealer): document ShopDetails class responsibility` |
| 74 | `Dealer\ShopOrders.aspx.cs` | `docs(dealer): document ShopOrders class responsibility` |
| 75 | `Dealer\StockTransactions.aspx.cs` | `docs(dealer): document StockTransactions class responsibility` |
| 76 | `Dealer\VehicleDetails.aspx.cs` | `docs(dealer): document VehicleDetails class responsibility` |
| 77 | `Dealer\VehicleLoading.aspx.cs` | `docs(dealer): document VehicleLoading class responsibility` |
| 78 | `Dealer\Vehicles.aspx.cs` | `docs(dealer): document Vehicles class responsibility` |
| 79 | `Dealer\VehicleStock.aspx.cs` | `docs(dealer): document VehicleStock class responsibility` |
| 80 | `Dealer\Villages.aspx.cs` | `docs(dealer): document Villages class responsibility` |
| 81 | `Dealer\WeeklyRoutePlans.aspx.cs` | `docs(dealer): document WeeklyRoutePlans class responsibility` |

`ash
git add Account\ChangePassword.aspx.cs && git commit -m "docs(account): document ChangePassword class responsibility"
git add Account\CreateAdmin.aspx.cs && git commit -m "docs(account): document CreateAdmin class responsibility"
git add Account\ForgotPassword.aspx.cs && git commit -m "docs(account): document ForgotPassword class responsibility"
git add Account\Login.aspx.cs && git commit -m "docs(account): document Login class responsibility"
git add Admin\AddCategory.aspx.cs && git commit -m "docs(admin): document AddCategory class responsibility"
git add Admin\AddDealer.aspx.cs && git commit -m "docs(admin): document AddDealer class responsibility"
git add Admin\AddProduct.aspx.cs && git commit -m "docs(admin): document AddProduct class responsibility"
git add Admin\AddUser.aspx.cs && git commit -m "docs(admin): document AddUser class responsibility"
git add Admin\Categories.aspx.cs && git commit -m "docs(admin): document Categories class responsibility"
git add Admin\Dashboard.aspx.cs && git commit -m "docs(admin): document Dashboard class responsibility"
git add Admin\DealerDetails.aspx.cs && git commit -m "docs(admin): document DealerDetails class responsibility"
git add Admin\Dealers.aspx.cs && git commit -m "docs(admin): document Dealers class responsibility"
git add Admin\Orders.aspx.cs && git commit -m "docs(admin): document Orders class responsibility"
git add Admin\Products.aspx.cs && git commit -m "docs(admin): document Products class responsibility"
git add Admin\ProductVariants.aspx.cs && git commit -m "docs(admin): document ProductVariants class responsibility"
git add Admin\Reports.aspx.cs && git commit -m "docs(admin): document Reports class responsibility"
git add Admin\Users.aspx.cs && git commit -m "docs(admin): document Users class responsibility"
git add Data\AppAuth.cs && git commit -m "docs(data): document AppAuth class responsibility"
git add Data\DatabaseHelper.cs && git commit -m "docs(data): document DatabaseHelper class responsibility"
git add Data\InventoryPdfParser.cs && git commit -m "docs(data): document InventoryPdfRow class responsibility"
git add Data\PasswordHelper.cs && git commit -m "docs(data): document PasswordHelper class responsibility"
git add Data\RouteScheduleSync.cs && git commit -m "docs(data): document RouteScheduleSync class responsibility"
git add Dealer\AddCompanyReceipt.aspx.cs && git commit -m "docs(dealer): document AddCompanyReceipt class responsibility"
git add Dealer\AddDispatch.aspx.cs && git commit -m "docs(dealer): document AddDispatch class responsibility"
git add Dealer\AddInventory.aspx.cs && git commit -m "docs(dealer): document AddInventory class responsibility"
git add Dealer\AddOrder.aspx.cs && git commit -m "docs(dealer): document AddOrder class responsibility"
git add Dealer\AddReconciliation.aspx.cs && git commit -m "docs(dealer): document AddReconciliation class responsibility"
git add Dealer\AddReturn.aspx.cs && git commit -m "docs(dealer): document AddReturn class responsibility"
git add Dealer\AddRoute.aspx.cs && git commit -m "docs(dealer): document AddRoute class responsibility"
git add Dealer\AddSalesman.aspx.cs && git commit -m "docs(dealer): document AddSalesman class responsibility"
git add Dealer\AddShop.aspx.cs && git commit -m "docs(dealer): document AddShop class responsibility"
git add Dealer\AddVehicle.aspx.cs && git commit -m "docs(dealer): document AddVehicle class responsibility"
git add Dealer\AddVillage.aspx.cs && git commit -m "docs(dealer): document AddVillage class responsibility"
git add Dealer\AddWeeklyRoutePlan.aspx.cs && git commit -m "docs(dealer): document AddWeeklyRoutePlan class responsibility"
git add Dealer\CompanyReceipts.aspx.cs && git commit -m "docs(dealer): document CompanyReceipts class responsibility"
git add Dealer\DailyClosing.aspx.cs && git commit -m "docs(dealer): document DailyClosing class responsibility"
git add Dealer\DispatchDetails.aspx.cs && git commit -m "docs(dealer): document DispatchDetails class responsibility"
git add Dealer\Dispatches.aspx.cs && git commit -m "docs(dealer): document Dispatches class responsibility"
git add Dealer\Inventory.aspx.cs && git commit -m "docs(dealer): document Inventory class responsibility"
git add Dealer\OrderDetails.aspx.cs && git commit -m "docs(dealer): document OrderDetails class responsibility"
git add Dealer\Orders.aspx.cs && git commit -m "docs(dealer): document Orders class responsibility"
git add Dealer\Reconciliations.aspx.cs && git commit -m "docs(dealer): document Reconciliations class responsibility"
git add Dealer\Reports.aspx.cs && git commit -m "docs(dealer): document Reports class responsibility"
git add Dealer\Returns.aspx.cs && git commit -m "docs(dealer): document Returns class responsibility"
git add Dealer\RouteDetails.aspx.cs && git commit -m "docs(dealer): document RouteDetails class responsibility"
git add Dealer\RouteHistory.aspx.cs && git commit -m "docs(dealer): document RouteHistory class responsibility"
git add Dealer\Routes.aspx.cs && git commit -m "docs(dealer): document Routes class responsibility"
git add Dealer\RouteVillageAssignment.aspx.cs && git commit -m "docs(dealer): document RouteVillageAssignment class responsibility"
git add Dealer\SalesmanDetails.aspx.cs && git commit -m "docs(dealer): document SalesmanDetails class responsibility"
git add Dealer\Salesmen.aspx.cs && git commit -m "docs(dealer): document Salesmen class responsibility"
git add Dealer\ShopDetails.aspx.cs && git commit -m "docs(dealer): document ShopDetails class responsibility"
git add Dealer\ShopOrders.aspx.cs && git commit -m "docs(dealer): document ShopOrders class responsibility"
git add Dealer\StockTransactions.aspx.cs && git commit -m "docs(dealer): document StockTransactions class responsibility"
git add Dealer\VehicleDetails.aspx.cs && git commit -m "docs(dealer): document VehicleDetails class responsibility"
git add Dealer\VehicleLoading.aspx.cs && git commit -m "docs(dealer): document VehicleLoading class responsibility"
git add Dealer\Vehicles.aspx.cs && git commit -m "docs(dealer): document Vehicles class responsibility"
git add Dealer\VehicleStock.aspx.cs && git commit -m "docs(dealer): document VehicleStock class responsibility"
git add Dealer\Villages.aspx.cs && git commit -m "docs(dealer): document Villages class responsibility"
git add Dealer\WeeklyRoutePlans.aspx.cs && git commit -m "docs(dealer): document WeeklyRoutePlans class responsibility"
``n
