using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class AdminUsers : Page
    {
        protected TextBox txtUserSearch;
        protected Repeater rptUsers;
        protected Literal litTotalUsers;
        protected Literal litActiveUsers;
        protected Literal litPendingUsers;
        protected Literal litInactiveUsers;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx?returnUrl=AdminUsers.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindUsers();
            }
        }

        private void BindUsers()
        {
            string search = txtUserSearch != null ? txtUserSearch.Text.Trim() : "";
            var list = new List<CitizenUser>();

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Citizen'", con);
                if (litTotalUsers != null) litTotalUsers.Text = cmdTotal.ExecuteScalar().ToString();

                SqlCommand cmdActive = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Citizen' AND Status = 'Active'", con);
                if (litActiveUsers != null) litActiveUsers.Text = cmdActive.ExecuteScalar().ToString();

                SqlCommand cmdPending = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Citizen' AND Status = 'Pending'", con);
                if (litPendingUsers != null) litPendingUsers.Text = cmdPending.ExecuteScalar().ToString();

                SqlCommand cmdInactive = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Citizen' AND Status = 'Inactive'", con);
                if (litInactiveUsers != null) litInactiveUsers.Text = cmdInactive.ExecuteScalar().ToString();

                string query = @"SELECT u.UserId, u.FullName, u.Email, u.State, u.District, u.Status, u.CreatedAt,
                                 (SELECT COUNT(*) FROM Schemes s WHERE s.IsActive = 1 AND (s.MaxIncomeLimit IS NULL OR s.MaxIncomeLimit >= u.AnnualIncome) AND (s.MinAge IS NULL OR s.MinAge <= u.Age) AND (s.MaxAge IS NULL OR s.MaxAge >= u.Age)) AS EligibleCount
                                 FROM Users u
                                 WHERE u.Role = 'Citizen'
                                 AND (@Search = '' OR u.FullName LIKE @SearchLike OR u.Email LIKE @SearchLike OR u.State LIKE @SearchLike)
                                 ORDER BY u.UserId DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Search", search);
                cmd.Parameters.AddWithValue("@SearchLike", "%" + search + "%");

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new CitizenUser
                    {
                        Id = Convert.ToInt32(dr["UserId"]),
                        FullName = dr["FullName"].ToString(),
                        Email = dr["Email"].ToString(),
                        State = dr["State"].ToString(),
                        District = dr["District"].ToString(),
                        Status = dr["Status"].ToString(),
                        RegisteredDate = Convert.ToDateTime(dr["CreatedAt"]).ToString("dd MMM yyyy"),
                        EligibleSchemesCount = Convert.ToInt32(dr["EligibleCount"])
                    });
                }
                dr.Close();
            }

            if (rptUsers != null)
            {
                rptUsers.DataSource = list;
                rptUsers.DataBind();
            }
        }

        protected void txtUserSearch_TextChanged(object sender, EventArgs e)
        {
            BindUsers();
        }

        protected void btnDeleteUser_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            int userId = int.Parse(btn.CommandArgument);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                SqlCommand delNotif = new SqlCommand("DELETE FROM Notifications WHERE UserId = @UserId", con);
                delNotif.Parameters.AddWithValue("@UserId", userId);
                delNotif.ExecuteNonQuery();

                SqlCommand delBook = new SqlCommand("DELETE FROM UserBookmarks WHERE UserId = @UserId", con);
                delBook.Parameters.AddWithValue("@UserId", userId);
                delBook.ExecuteNonQuery();

                SqlCommand delApps = new SqlCommand("DELETE FROM Applications WHERE UserId = @UserId", con);
                delApps.Parameters.AddWithValue("@UserId", userId);
                delApps.ExecuteNonQuery();

                SqlCommand delDocs = new SqlCommand("DELETE FROM UserDocuments WHERE UserId = @UserId", con);
                delDocs.Parameters.AddWithValue("@UserId", userId);
                delDocs.ExecuteNonQuery();

                SqlCommand delUser = new SqlCommand("DELETE FROM Users WHERE UserId = @UserId", con);
                delUser.Parameters.AddWithValue("@UserId", userId);
                delUser.ExecuteNonQuery();
            }

            BindUsers();
        }
    }
}
