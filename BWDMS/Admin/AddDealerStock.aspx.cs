using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using BWDMS.Data;

namespace BWDMS.Admin
{
    public partial class AddDealerStock : Page
    {
        private int DealerId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id)
                    ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Account/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                BindVariants();
            }
        }
        private void BindVariants()
        {
            string query = @"
                SELECT
                    v.ProductVariantId,
                    Label = p.ProductName + ' - ' + v.VariantName,
                    PacketsPerBox = ISNULL(
                        (
                            SELECT TOP 1 po.PacketsPerUnit
                            FROM ProductUnitOptions po
                            INNER JOIN SellingUnits u ON u.UnitId = po.UnitId
                            WHERE po.ProductVariantId = v.ProductVariantId
                              AND u.UnitCode = 'BOX'
                              AND po.PacketsPerUnit > 0
                        ), 200)
                FROM ProductVariants v
                INNER JOIN Products p ON p.ProductId = v.ProductId
                WHERE v.IsActive = 1 AND p.IsActive = 1
                ORDER BY p.ProductName, v.SortOrder, v.VariantName";

            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                dt.Columns.Add("Conversion", typeof(string));
                dt.Columns.Add("Preview", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    int packetsPerBox = Convert.ToInt32(row["PacketsPerBox"]);
                    row["Conversion"] =
                        "1 box = " + packetsPerBox + " pkt = " +
                        (packetsPerBox / 20) + " patti";
                    row["Preview"] = "auto on save";
                }

                rptStock.DataSource = dt;
                rptStock.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (DealerId <= 0)
            {
                Show("Select a dealer from the Dealers list.", false);
                return;
            }

            int savedRows = 0;
            int totalPackets = 0;

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();

                foreach (RepeaterItem item in rptStock.Items)
                {
                    HiddenField hdn =
                        (HiddenField)item.FindControl("hdnVariantId");
                    TextBox txt =
                        (TextBox)item.FindControl("txtBox");

                    int variantId;
                    int boxes;

                    if (hdn == null ||
                        !int.TryParse(hdn.Value, out variantId) ||
                        variantId <= 0 ||
                        txt == null ||
                        !int.TryParse(txt.Text.Trim(), out boxes) ||
                        boxes <= 0)
                    {
                        continue;
                    }

                    int packetsPerBox = PacketsPerBox(con, variantId);
                    int packets = boxes * packetsPerBox;
                    int pattis = packets / 20;

                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
                                IF EXISTS (SELECT 1 FROM Inventory
                                           WHERE DealerId = @DealerId
                                             AND ProductVariantId = @VariantId)
                                    UPDATE Inventory
                                    SET QuantityPackets = QuantityPackets + @Packets,
                                        UpdatedBy = @UserId,
                                        UpdatedAt = GETDATE()
                                    WHERE DealerId = @DealerId
                                      AND ProductVariantId = @VariantId
                                ELSE
                                    INSERT INTO Inventory
                                    (DealerId, ProductVariantId, QuantityPackets,
                                     ReorderLevel, UpdatedBy, UpdatedAt)
                                    VALUES
                                    (@DealerId, @VariantId, @Packets, 0,
                                     @UserId, GETDATE())", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@DealerId", DealerId);
                                cmd.Parameters.AddWithValue("@VariantId", variantId);
                                cmd.Parameters.AddWithValue("@Packets", packets);
                                cmd.Parameters.AddWithValue("@UserId",
                                    Convert.ToInt32(Session["UserId"]));
                                cmd.ExecuteNonQuery();
                            }

                            int txId;
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO StockTransactions
                                (DealerId, TransactionType, TransactionDate,
                                 ReferenceNo, Remarks, CreatedBy, CreatedAt)
                                VALUES
                                (@DealerId, 'Stock In', GETDATE(), NULL,
                                 'Added by admin to dealer warehouse',
                                 @UserId, GETDATE());
                                SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@DealerId", DealerId);
                                cmd.Parameters.AddWithValue("@UserId",
                                    Convert.ToInt32(Session["UserId"]));
                                txId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            int unitId = PacketUnitId(con, tx);
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO StockTransactionDetails
                                (StockTransactionId, ProductVariantId, UnitId,
                                 Quantity, QuantityPackets)
                                VALUES
                                (@TxId, @VariantId, @UnitId, @Packets, @Packets)",
                                con, tx))
                            {
                                cmd.Parameters.AddWithValue("@TxId", txId);
                                cmd.Parameters.AddWithValue("@VariantId", variantId);
                                cmd.Parameters.AddWithValue("@UnitId", unitId);
                                cmd.Parameters.AddWithValue("@Packets", packets);
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                    savedRows++;
                    totalPackets += packets;
                }
            }

            if (savedRows == 0)
            {
                Show("Enter boxes in at least one row.", false);
                return;
            }

            Show("Stock added: " + savedRows + " product(s), " +
                 totalPackets + " packets.", true);
            BindVariants();
        }

        private static int PacketsPerBox(SqlConnection con, int variantId)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT TOP 1 po.PacketsPerUnit
                FROM ProductUnitOptions po
                INNER JOIN SellingUnits u ON u.UnitId = po.UnitId
                WHERE po.ProductVariantId = @Id
                  AND u.UnitCode = 'BOX'
                  AND po.PacketsPerUnit > 0", con))
            {
                cmd.Parameters.AddWithValue("@Id", variantId);
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value
                    ? 200 : Convert.ToInt32(value);
            }
        }

        private static int PacketUnitId(SqlConnection con, SqlTransaction tx)
        {
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 1 UnitId FROM SellingUnits
                  WHERE UnitCode = 'PKT'", con, tx))
            {
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value
                    ? 0 : Convert.ToInt32(value);
            }
        }

        private void Show(string message, bool success)
        {
            lblMessage.Visible = true;
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}
