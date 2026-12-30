using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Curb.Models;

namespace Curb
{
    public partial class MySpaces : Page
    {
        protected Repeater rptSpaces;
        protected Label lblMsg;

        // Logged-in user id (saved in Session at login)
        private int OwnerId
        {
            get { return Session["UserId"] == null ? 0 : Convert.ToInt32(Session["UserId"]); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (OwnerId == 0)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (!IsPostBack) LoadSpaces();
        }

        // ---------------------------------------------------------------
        // One SqlDataAdapter that knows how to SELECT, UPDATE and DELETE
        // ---------------------------------------------------------------
        private SqlDataAdapter CreateAdapter(SqlConnection con)
        {
            // SELECT: this owner's spaces with type name, booking count and earnings
            var da = new SqlDataAdapter(
                "SELECT s.SpaceId, s.Title, s.Area, s.City, st.TypeName, s.PricePerHour, " +
                "       s.IsOpen, s.Status, " +
                "       ISNULL(bk.Cnt, 0)   AS BookingsCount, " +
                "       ISNULL(bk.Total, 0) AS EarningsTotal " +
                "FROM Spaces s " +
                "JOIN SpaceTypes st ON st.SpaceTypeId = s.SpaceTypeId " +
                "LEFT JOIN (SELECT SpaceId, COUNT(*) AS Cnt, SUM(Amount) AS Total " +
                "           FROM Bookings WHERE Status IN ('Active','Completed') " +
                "           GROUP BY SpaceId) bk ON bk.SpaceId = s.SpaceId " +
                "WHERE s.OwnerId = @o " +
                "ORDER BY s.SpaceId DESC", con);
            da.SelectCommand.Parameters.AddWithValue("@o", OwnerId);

            // UPDATE: price and open/closed (OwnerId in WHERE so nobody can edit another user's space)
            da.UpdateCommand = new SqlCommand(
                "UPDATE Spaces SET PricePerHour = @p, IsOpen = @i " +
                "WHERE SpaceId = @id AND OwnerId = @o", con);
            var price = da.UpdateCommand.Parameters.Add("@p", SqlDbType.Decimal, 0, "PricePerHour");
            price.Precision = 8;
            price.Scale = 2;
            da.UpdateCommand.Parameters.Add("@i", SqlDbType.Bit, 0, "IsOpen");
            var uid = da.UpdateCommand.Parameters.Add("@id", SqlDbType.Int, 0, "SpaceId");
            uid.SourceVersion = DataRowVersion.Original;
            da.UpdateCommand.Parameters.AddWithValue("@o", OwnerId);

            // DELETE
            da.DeleteCommand = new SqlCommand(
                "DELETE FROM Spaces WHERE SpaceId = @id AND OwnerId = @o", con);
            var did = da.DeleteCommand.Parameters.Add("@id", SqlDbType.Int, 0, "SpaceId");
            did.SourceVersion = DataRowVersion.Original;   // a deleted row only has its Original values
            da.DeleteCommand.Parameters.AddWithValue("@o", OwnerId);

            return da;
        }

        // SELECT: fill a DataTable (disconnected) and bind it
        private void LoadSpaces()
        {
            var dt = new DataTable();
            using (var con = Db.GetConnection())
            {
                CreateAdapter(con).Fill(dt);
            }
            rptSpaces.DataSource = dt;
            rptSpaces.DataBind();
        }

        // UPDATE and DELETE buttons inside the repeater
        protected void RptSpaces_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int spaceId = Convert.ToInt32(e.CommandArgument);

            try
            {
                var dt = new DataTable();
                using (var con = Db.GetConnection())
                {
                    var da = CreateAdapter(con);
                    da.Fill(dt);

                    DataRow[] found = dt.Select("SpaceId = " + spaceId);
                    if (found.Length == 0)
                    {
                        Show("Space not found.", false);
                        return;
                    }
                    DataRow row = found[0];

                    if (e.CommandName == "save")
                    {
                        decimal newPrice;
                        string text = ((TextBox)e.Item.FindControl("txtPrice")).Text.Trim();
                        if (!decimal.TryParse(text, out newPrice) || newPrice <= 0)
                        {
                            Show("Please enter a valid price greater than 0.", false);
                            return;
                        }

                        row["PricePerHour"] = newPrice;
                        row["IsOpen"] = ((CheckBox)e.Item.FindControl("chkOpen")).Checked;
                        da.Update(dt);                 // runs UpdateCommand
                        Show("Space S-" + spaceId + " updated.", true);
                    }
                    else if (e.CommandName == "delete")
                    {
                        row.Delete();
                        da.Update(dt);                 // runs DeleteCommand
                        Show("Space S-" + spaceId + " deleted.", true);
                    }
                }
            }
            catch (SqlException ex)
            {
                // 547 = foreign key conflict: this space already has bookings
                if (ex.Number == 547)
                    Show("This space already has bookings, so it can't be deleted. Untick Open to close it instead.", false);
                else
                    Show("Database error: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                Show("Something went wrong: " + ex.Message, false);
            }

            LoadSpaces();   // refresh the list from the database
        }

        private void Show(string message, bool success)
        {
            lblMsg.Text = message;
            lblMsg.CssClass = success ? "text-success" : "text-danger";
        }
    }
}