using System;
using System.Data;
using System.Data.SqlClient;
using BWDMS.Data;

namespace BWDMS.Salesman
{
    public partial class Routes : System.Web.UI.Page
    {
        private int SalesmanId
        {
            get { return Convert.ToInt32(Session["UserId"]); }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                System.Web.HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddYears(-1));

            Response.Cache.SetRevalidation(
                System.Web.HttpCacheRevalidation.AllCaches);


            if (Session["UserId"] == null)
            {
                Response.Redirect(
                    "~/Account/Login.aspx",
                    false);

                Context.ApplicationInstance.CompleteRequest();

                return;
            }

            if (Session["UserRole"] == null ||
                !Session["UserRole"].ToString().Equals(
                    "Salesman",
                    StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect(
                    BWDMS.Data.AppAuth.HomeUrl(Session["UserRole"]),
                    false);

                Context.ApplicationInstance.CompleteRequest();

                return;
            }


            if (!IsPostBack)
            {
                LoadRoute();

                LoadStock();

                LoadStops();

                if (Request.QueryString["saved"] == "1")
                {
                    ShowMessage(
                        "Saved successfully.",
                        true);
                }
            }
        }


        // ============================================================
        // ROUTE SUMMARY
        //
        // The salesman's first route schedule drives the header card.
        // Routes are permanent; a schedule is the repeatable visit.
        // ============================================================

        private void LoadRoute()
        {
            string query = @"
                SELECT TOP 1
                    r.RouteName,
                    ISNULL(r.RouteType, N'') AS RouteType,
                    rs.DayOfWeek,
                    ISNULL(v.VehicleNumber, '-') AS VehicleNumber,
                    VillageCount =
                        ISNULL(
                            (
                                SELECT COUNT(*)
                                FROM RouteVillageSchedules rvs
                                WHERE rvs.RouteScheduleId =
                                      rs.RouteScheduleId
                                  AND rvs.IsActive = 1
                            ),
                            0),
                    rs.IsActive,
                    ISNULL(rs.IsClosed, 0) AS IsClosed,
                    rs.StockDate
                FROM RouteSchedules rs
                INNER JOIN Routes r
                    ON r.RouteId = rs.RouteId
                LEFT JOIN Vehicles v
                    ON v.VehicleId = rs.VehicleId
                WHERE rs.SalesmanId = @SalesmanId
                  AND rs.IsActive = 1
                  AND r.IsActive = 1
                  AND
                  (
                      (
                          rs.DayOfWeek = DATENAME(WEEKDAY, GETDATE())
                          AND
                          (
                              ISNULL(rs.IsClosed, 0) = 0
                              OR rs.StockDate IS NULL
                              OR rs.StockDate <> CAST(GETDATE() AS DATE)
                          )
                      )
                      OR ISNULL(r.RouteType, N'') = N'Order Taking'
                  )
                ORDER BY
                    CASE WHEN rs.DayOfWeek = DATENAME(WEEKDAY, GETDATE())
                              AND ISNULL(rs.IsClosed, 0) = 0
                         THEN 0 ELSE 1 END,
                    r.RouteName, rs.RouteScheduleId";

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@SalesmanId",
                        SqlDbType.Int).Value = SalesmanId;

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    if (dt.Rows.Count == 0)
                    {
                        lblRouteName.Text = "No route assigned";
                        lblRouteStatus.Text = "Unassigned";
                        rtPill.Attributes["class"] = "rt-pill off";
                        lblVillages.Text = "0 villages";
                        lblVehicle.Text = "-";

                        return;
                    }

                    DataRow row = dt.Rows[0];

                    bool isActive =
                        row["IsActive"] != DBNull.Value &&
                        Convert.ToBoolean(row["IsActive"]);

                    int villageCount = Convert.ToInt32(row["VillageCount"]);

                    string routeType =
                        Convert.ToString(row["RouteType"]);
                    string day =
                        Convert.ToString(row["DayOfWeek"]);

                    bool isOrderTaking =
                        routeType.Equals("Order Taking",
                            StringComparison.OrdinalIgnoreCase);

                    lblRouteName.Text =
                        Convert.ToString(row["RouteName"]);

                    lblVehicle.Text = isOrderTaking
                        ? day
                        : Convert.ToString(row["VehicleNumber"]);

                    bool isClosed =
                        row["IsClosed"] != DBNull.Value &&
                        Convert.ToBoolean(row["IsClosed"]) &&
                        row["StockDate"] != DBNull.Value &&
                        Convert.ToDateTime(row["StockDate"]).Date ==
                        DateTime.Today;

                    lblRouteStatus.Text =
                        isOrderTaking ? "Order Taking"
                        : isClosed ? "Route Closed"
                        : isActive ? "On Route" : "Inactive";

                    rtPill.Attributes["class"] =
                        isActive && !isClosed && !isOrderTaking
                            ? "rt-pill"
                            : "rt-pill off";

                    btnSummaryClose.Enabled =
                        !isOrderTaking && !isClosed;

                    if (isOrderTaking)
                    {
                        ShowMessage(
                            "Today's ready-stock route is closed. " +
                            "This is your next order-taking route (" +
                            day + ").",
                            true);
                    }
                    else if (isClosed)
                    {
                        ShowMessage(
                            "Route closed for today. No more bills can " +
                            "be made. Your order-taking route is now on " +
                            "the dashboard.",
                            true);
                    }

                    lblVillages.Text =
                        villageCount == 1
                            ? "1 village"
                            : villageCount + " villages";
                }
            }
        }


        // ============================================================
        // VEHICLE STOCK — Loaded / Remaining boxes for the header card
        // ============================================================

        private void LoadStock()
        {
            string query = @"
                SELECT TOP 1
                    vs.LoadedPackets,
                    vs.SoldPackets,
                    vs.ReturnedPackets,
                    vs.DamagedPackets
                FROM VehicleStock vs
                WHERE (vs.SalesmanId = @SalesmanId
                       OR vs.SalesmanId IS NULL)
                  AND vs.StockDate = CAST(GETDATE() AS DATE)
                ORDER BY vs.VehicleStockId DESC";

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@SalesmanId",
                        SqlDbType.Int).Value = SalesmanId;

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    if (dt.Rows.Count == 0)
                    {
                        lblLoaded.Text = "0 Box";
                        lblRemaining.Text = "0 Box";

                        return;
                    }

                    DataRow row = dt.Rows[0];

                    int loaded = ToInt(row["LoadedPackets"]);
                    int remaining = loaded
                        - ToInt(row["SoldPackets"])
                        - ToInt(row["ReturnedPackets"])
                        - ToInt(row["DamagedPackets"]);

                    if (remaining < 0)
                    {
                        remaining = 0;
                    }

                    lblLoaded.Text = loaded + " Box";
                    lblRemaining.Text = remaining + " Box";
                }
            }
        }


        private static int ToInt(object value)
        {
            return value == null || value == DBNull.Value
                ? 0
                : Convert.ToInt32(value);
        }


        // ============================================================
        // ROUTE STOPS
        //
        // Shops that sit on this salesman's routes / schedules.
        // A shop can be tied to a route, a schedule, or both.
        // ============================================================

        private void LoadStops()
        {
            string query = @"
                SELECT
                    s.ShopId,
                    s.ShopName,
                    ISNULL(vi.VillageName, '-') AS VillageName,
                    IsVisited =
                        CASE
                            WHEN EXISTS
                            (
                                SELECT 1
                                FROM Orders o
                                WHERE o.ShopId = s.ShopId
                                  AND o.OrderDate =
                                      CAST(GETDATE() AS DATE)
                            )
                            THEN 1
                            ELSE 0
                        END
                FROM Shops s
                INNER JOIN Villages vi
                    ON vi.VillageId = s.VillageId
                INNER JOIN RouteVillages rv
                    ON rv.VillageId = s.VillageId
                   AND rv.IsActive = 1
                INNER JOIN Routes r
                    ON r.RouteId = rv.RouteId
                   AND r.IsActive = 1
                INNER JOIN RouteSchedules rs
                    ON rs.RouteId = r.RouteId
                   AND rs.SalesmanId = @SalesmanId
                   AND rs.IsActive = 1
                   AND rs.DayOfWeek = DATENAME(WEEKDAY, GETDATE())
                WHERE s.IsActive = 1
                ORDER BY rs.DayOfWeek, rv.VisitSequence, s.ShopName";

            DataTable dt = new DataTable();

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@SalesmanId",
                        SqlDbType.Int).Value = SalesmanId;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            gvRoutes.DataSource = dt;
            gvRoutes.DataBind();

            lblStopCount.Text = dt.Rows.Count.ToString();
        }


        protected void btnSummaryClose_Click(
            object sender,
            EventArgs e)
        {
            var summary = new System.Text.StringBuilder();

            string stockQuery = @"
                SELECT
                    p.ProductName + ' - ' + v.VariantName AS Product,
                    SUM(
                        ISNULL(vs.LoadedPackets, 0)
                        - ISNULL(vs.SoldPackets, 0)
                        - ISNULL(vs.ReturnedPackets, 0)
                        - ISNULL(vs.DamagedPackets, 0)
                    ) AS Remaining
                FROM VehicleStock vs
                INNER JOIN ProductVariants v
                    ON v.ProductVariantId = vs.ProductVariantId
                INNER JOIN Products p
                    ON p.ProductId = v.ProductId
                WHERE (vs.SalesmanId = @SalesmanId
                       OR vs.SalesmanId IS NULL)
                  AND vs.StockDate = CAST(GETDATE() AS DATE)
                GROUP BY p.ProductName, v.VariantName
                ORDER BY p.ProductName, v.VariantName";

            int total = 0;

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(stockQuery, con))
                {
                    cmd.Parameters.Add(
                        "@SalesmanId",
                        SqlDbType.Int).Value = SalesmanId;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int remaining = ToInt(reader["Remaining"]);
                            total += remaining;

                            summary.Append(
                                Server.HtmlEncode(
                                    reader["Product"].ToString()) +
                                ": " + remaining + " pkt<br />");
                        }
                    }
                }

                if (summary.Length == 0)
                {
                    summary.Append("No stock on vehicle.<br />");
                }

                summary.Insert(0, "Remaining vehicle stock:<br />");
                summary.Append("<strong>Total: " + total +
                               " packets</strong>");

                // Close today's ready-stock schedule so no new bills
                // can be raised against it.
                using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE rs
                    SET IsClosed = 1,
                        StockDate = CAST(GETDATE() AS DATE),
                        ClosedAt = GETDATE()
                    FROM RouteSchedules rs
                    INNER JOIN Routes r ON r.RouteId = rs.RouteId
                    WHERE rs.SalesmanId = @SalesmanId
                      AND rs.DayOfWeek = DATENAME(WEEKDAY, GETDATE())
                      AND ISNULL(rs.IsClosed, 0) = 0
                      AND ISNULL(r.RouteType, N'') <> N'Order Taking'", con))
                {
                    cmd.Parameters.Add(
                        "@SalesmanId",
                        SqlDbType.Int).Value = SalesmanId;

                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage(
                summary.ToString() +
                "<br />Route closed for today. No more bills can be " +
                "made. Your order-taking route is now on the dashboard.",
                true);

            LoadRoute();
            LoadStock();
            LoadStops();
        }


        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.Visible = true;
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }

        // ------------------------------------------------------------
        // PAGING
        //
        // The new index has to be applied before the grid is rebound,
        // otherwise the postback lands back on the page it came from.
        // ------------------------------------------------------------

        protected void gvRoutes_PageIndexChanging(
            object sender,
            System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gvRoutes.PageIndex = e.NewPageIndex;

            LoadStops();
        }

    }
}
