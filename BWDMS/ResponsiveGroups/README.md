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
