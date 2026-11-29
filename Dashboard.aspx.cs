using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class Dashboard : Page
    {
        protected Literal litFirstName;
        protected Literal litTotalSchemes;
        protected Literal litEligibleSchemes;
        protected Literal litSavedSchemes;
        protected Literal litNotifCount;
        protected Literal litProfilePercent;
        protected HtmlGenericControl barProfileFill;
        protected Repeater rptRecentNotifs;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=Dashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            var user = Session["User"] as CitizenUser;

            if (user != null && litFirstName != null)
            {
                string firstName = user.FullName.Split(' ')[0];
                litFirstName.Text = firstName;
            }

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                // 1. Total Active Schemes
                SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM Schemes WHERE IsActive = 1", con);
                int totalSchemes = Convert.ToInt32(cmdTotal.ExecuteScalar());
                if (litTotalSchemes != null) litTotalSchemes.Text = totalSchemes.ToString();

                // 2. Eligible Schemes count based on user's Age & Income
                int age = user != null ? user.Age : 25;
                decimal income = user != null ? user.AnnualIncome : 100000;
                SqlCommand cmdElig = new SqlCommand("SELECT COUNT(*) FROM Schemes WHERE IsActive = 1 AND (MaxIncomeLimit IS NULL OR MaxIncomeLimit >= @Income) AND (MinAge IS NULL OR MinAge <= @Age) AND (MaxAge IS NULL OR MaxAge >= @Age)", con);
                cmdElig.Parameters.AddWithValue("@Income", income);
                cmdElig.Parameters.AddWithValue("@Age", age);
                int eligCount = Convert.ToInt32(cmdElig.ExecuteScalar());
                if (litEligibleSchemes != null) litEligibleSchemes.Text = eligCount.ToString();

                // 3. Saved Schemes count
                SqlCommand cmdSaved = new SqlCommand("SELECT COUNT(*) FROM UserBookmarks WHERE UserId = @UserId", con);
                cmdSaved.Parameters.AddWithValue("@UserId", userId);
                int savedCount = Convert.ToInt32(cmdSaved.ExecuteScalar());
                if (litSavedSchemes != null) litSavedSchemes.Text = savedCount.ToString();

                // 4. Unread Notifications count
                SqlCommand cmdNotif = new SqlCommand("SELECT COUNT(*) FROM Notifications WHERE UserId = @UserId AND IsRead = 0", con);
                cmdNotif.Parameters.AddWithValue("@UserId", userId);
                int unreadCount = Convert.ToInt32(cmdNotif.ExecuteScalar());
                if (litNotifCount != null) litNotifCount.Text = unreadCount.ToString();

                // 5. Profile Completion Percent from DB
                SqlCommand cmdProf = new SqlCommand("SELECT ProfileCompletionPercent FROM Users WHERE UserId = @UserId", con);
                cmdProf.Parameters.AddWithValue("@UserId", userId);
                object pctObj = cmdProf.ExecuteScalar();
                int pct = pctObj != null && pctObj != DBNull.Value ? Convert.ToInt32(pctObj) : 50;
                if (litProfilePercent != null) litProfilePercent.Text = pct.ToString();
                if (barProfileFill != null) barProfileFill.Style["width"] = pct + "%";

                // 6. Recent Notifications (top 3)
                SqlCommand cmdRecent = new SqlCommand("SELECT TOP 3 NotificationId, Title, IsRead, CreatedAt FROM Notifications WHERE UserId = @UserId ORDER BY CreatedAt DESC", con);
                cmdRecent.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader dr = cmdRecent.ExecuteReader();
                var list = new List<NotificationItem>();
                while (dr.Read())
                {
                    DateTime dt = Convert.ToDateTime(dr["CreatedAt"]);
                    list.Add(new NotificationItem
                    {
                        Id = Convert.ToInt32(dr["NotificationId"]),
                        Title = dr["Title"].ToString(),
                        IsRead = Convert.ToBoolean(dr["IsRead"]),
                        TimeAgo = dt.ToString("dd MMM yyyy")
                    });
                }
                dr.Close();

                if (rptRecentNotifs != null)
                {
                    rptRecentNotifs.DataSource = list;
                    rptRecentNotifs.DataBind();
                }
            }
        }
    }
}
