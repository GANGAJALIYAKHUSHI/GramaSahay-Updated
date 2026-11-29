using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class AdminReports : Page
    {
        protected Literal litTotalUsers;
        protected Literal litTotalApplications;
        protected Literal litActiveSchemes;
        protected Literal litDocsUploaded;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx?returnUrl=AdminReports.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadReportStats();
            }
        }

        private void LoadReportStats()
        {
            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                SqlCommand cmdUsers = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Citizen'", con);
                if (litTotalUsers != null) litTotalUsers.Text = cmdUsers.ExecuteScalar().ToString();

                SqlCommand cmdApps = new SqlCommand("SELECT COUNT(*) FROM Applications", con);
                if (litTotalApplications != null) litTotalApplications.Text = cmdApps.ExecuteScalar().ToString();

                SqlCommand cmdSchemes = new SqlCommand("SELECT COUNT(*) FROM Schemes WHERE IsActive = 1", con);
                if (litActiveSchemes != null) litActiveSchemes.Text = cmdSchemes.ExecuteScalar().ToString();

                SqlCommand cmdDocs = new SqlCommand("SELECT COUNT(*) FROM UserDocuments", con);
                if (litDocsUploaded != null) litDocsUploaded.Text = cmdDocs.ExecuteScalar().ToString();
            }
        }
    }
}
