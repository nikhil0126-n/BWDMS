using System;
using System.Data;
using System.Data.SqlClient;
using BWDMS.Data;

namespace BWDMS.Dealer
{
    /// <summary>
    /// Code-behind for the Villages screen (Dealer area).
    /// </summary>
    public partial class Villages : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {

            Response.Cache.SetCacheability(
                System.Web.HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            Response.Cache.SetRevalidation(
                System.Web.HttpCacheRevalidation.AllCaches);



            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }


            if (Session["UserRole"] == null ||
                Session["UserRole"].ToString() != "Dealer")
            {
                Response.Redirect(BWDMS.Data.AppAuth.HomeUrl(Session["UserRole"]));
                return;
            }



            if (!IsPostBack)
            {
                LoadVillages();
            }
        }



        private void LoadVillages()
        {
            try
            {
                string query = @"
                    SELECT
                        VillageId,
                        VillageName,
                        Taluka,
                        District,
                        Pincode,
                        IsActive
                    FROM Villages
                    WHERE DealerId = @DealerId
                    ORDER BY
                        VillageName ASC";


                using (SqlConnection con =
                    DatabaseHelper.GetConnection())
                {
                    con.Open();


                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@DealerId",
                            Convert.ToInt32(Session["UserId"]));
                        using (SqlDataAdapter da =
                            new SqlDataAdapter(cmd))
                        {
                            DataTable dt =
                                new DataTable();


                            da.Fill(dt);


                            gvVillages.DataSource =
                                dt;

                            gvVillages.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write(
                    "<script>alert('Error loading villages: " +
                    Server.HtmlEncode(ex.Message) +
                    "');</script>");
            }
        }

        // ------------------------------------------------------------
        // PAGING
        //
        // The new index has to be applied before the grid is rebound,
        // otherwise the postback lands back on the page it came from.
        // ------------------------------------------------------------

        protected void gvVillages_PageIndexChanging(
            object sender,
            System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gvVillages.PageIndex = e.NewPageIndex;

            LoadVillages();
        }

    }
}