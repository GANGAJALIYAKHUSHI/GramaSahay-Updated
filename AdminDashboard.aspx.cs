using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class AdminDashboard : Page
    {
        protected Literal litTotalUsers;
        protected Literal litActiveSchemes;
        protected Literal litTotalBookmarks;
        protected Literal litTotalApplications;
        protected Repeater rptRecentUsers;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx?returnUrl=AdminDashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadAdminStats();
            }
        }

        private void LoadAdminStats()
        {
            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                SqlCommand cmdUsers = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Citizen'", con);
                if (litTotalUsers != null) litTotalUsers.Text = cmdUsers.ExecuteScalar().ToString();

                SqlCommand cmdSchemes = new SqlCommand("SELECT COUNT(*) FROM Schemes WHERE IsActive = 1", con);
                if (litActiveSchemes != null) litActiveSchemes.Text = cmdSchemes.ExecuteScalar().ToString();

                SqlCommand cmdBookmarks = new SqlCommand("SELECT COUNT(*) FROM UserBookmarks", con);
                if (litTotalBookmarks != null) litTotalBookmarks.Text = cmdBookmarks.ExecuteScalar().ToString();

                SqlCommand cmdApps = new SqlCommand("SELECT COUNT(*) FROM Applications", con);
                if (litTotalApplications != null) litTotalApplications.Text = cmdApps.ExecuteScalar().ToString();

                SqlCommand cmdRecent = new SqlCommand("SELECT TOP 5 UserId, FullName, Email, State, Status, CreatedAt FROM Users WHERE Role = 'Citizen' ORDER BY CreatedAt DESC", con);
                SqlDataReader dr = cmdRecent.ExecuteReader();
                var list = new List<CitizenUser>();
                while (dr.Read())
                {
                    list.Add(new CitizenUser
                    {
                        Id = Convert.ToInt32(dr["UserId"]),
                        FullName = dr["FullName"].ToString(),
                        Email = dr["Email"].ToString(),
                        State = dr["State"].ToString(),
                        Status = dr["Status"].ToString(),
                        RegisteredDate = Convert.ToDateTime(dr["CreatedAt"]).ToString("dd MMM yyyy")
                    });
                }
                dr.Close();

                if (rptRecentUsers != null)
                {
                    rptRecentUsers.DataSource = list;
                    rptRecentUsers.DataBind();
                }
            }
        }
    }
}
