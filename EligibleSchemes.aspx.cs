using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class EligibleSchemes : Page
    {
        protected Panel pnlApplySuccess;
        protected LinkButton btnCloseToast;
        protected TextBox txtSearch;
        protected DropDownList ddlCategory;
        protected Repeater rptSchemes;
        protected Literal litModalApplicant;
        protected Literal litModalCatState;
        protected HiddenField hfApplySchemeId;
        protected Button btnConfirmApplyServer;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=EligibleSchemes.aspx");
                return;
            }

            if (!IsPostBack)
            {
                var user = Session["User"] as CitizenUser;
                if (user != null)
                {
                    if (litModalApplicant != null) litModalApplicant.Text = user.FullName;
                    if (litModalCatState != null) litModalCatState.Text = user.Caste + " &bull; " + user.State;
                }
                BindSchemes();
            }
        }

        private void BindSchemes()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            string search = txtSearch != null ? txtSearch.Text.Trim() : "";
            string category = ddlCategory != null ? ddlCategory.SelectedValue : "All";

            var list = new List<Scheme>();
            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.SchemeId, s.SchemeName, s.Ministry, c.CategoryName, c.IconClass,
                                 s.BenefitDescription, s.DetailedDescription, s.MaxIncomeLimit, s.MinAge, s.MaxAge,
                                 CASE WHEN b.BookmarkId IS NOT NULL THEN 1 ELSE 0 END AS IsSaved,
                                 CASE WHEN a.ApplicationId IS NOT NULL THEN 1 ELSE 0 END AS IsApplied
                                 FROM Schemes s
                                 INNER JOIN Categories c ON s.CategoryId = c.CategoryId
                                 LEFT JOIN UserBookmarks b ON b.SchemeId = s.SchemeId AND b.UserId = @UserId
                                 LEFT JOIN Applications a ON a.SchemeId = s.SchemeId AND a.UserId = @UserId
                                 WHERE s.IsActive = 1
                                 AND (@Category = 'All' OR c.CategoryName = @Category)
                                 AND (@Search = '' OR s.SchemeName LIKE @SearchLike OR s.Ministry LIKE @SearchLike OR c.CategoryName LIKE @SearchLike)
                                 ORDER BY s.SchemeId ASC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Category", category);
                cmd.Parameters.AddWithValue("@Search", search);
                cmd.Parameters.AddWithValue("@SearchLike", "%" + search + "%");

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string iconClass = dr["IconClass"] != DBNull.Value ? dr["IconClass"].ToString() : "badge-agri";
                    if (iconClass == "badge-education") iconClass = "badge-edu";
                    if (iconClass == "badge-employment") iconClass = "badge-emp";

                    list.Add(new Scheme
                    {
                        Id = Convert.ToInt32(dr["SchemeId"]),
                        Name = dr["SchemeName"].ToString(),
                        Ministry = dr["Ministry"].ToString(),
                        Category = dr["CategoryName"].ToString(),
                        CategoryCssClass = iconClass,
                        Benefit = dr["BenefitDescription"].ToString(),
                        Description = dr["DetailedDescription"].ToString(),
                        MaxIncome = dr["MaxIncomeLimit"] != DBNull.Value ? Convert.ToDecimal(dr["MaxIncomeLimit"]) : 0,
                        MinAge = dr["MinAge"] != DBNull.Value ? Convert.ToInt32(dr["MinAge"]) : 18,
                        MaxAge = dr["MaxAge"] != DBNull.Value ? Convert.ToInt32(dr["MaxAge"]) : 65,
                        IsSaved = Convert.ToInt32(dr["IsSaved"]) == 1,
                        IsApplied = Convert.ToInt32(dr["IsApplied"]) == 1
                    });
                }
                dr.Close();
            }

            if (rptSchemes != null)
            {
                rptSchemes.DataSource = list;
                rptSchemes.DataBind();
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindSchemes();
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSchemes();
        }

        protected void btnToggleBookmark_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            int schemeId = Convert.ToInt32(btn.CommandArgument);
            int userId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM UserBookmarks WHERE UserId = @UserId AND SchemeId = @SchemeId", con);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@SchemeId", schemeId);
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (exists > 0)
                {
                    SqlCommand delCmd = new SqlCommand("DELETE FROM UserBookmarks WHERE UserId = @UserId AND SchemeId = @SchemeId", con);
                    delCmd.Parameters.AddWithValue("@UserId", userId);
                    delCmd.Parameters.AddWithValue("@SchemeId", schemeId);
                    delCmd.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand insCmd = new SqlCommand("INSERT INTO UserBookmarks (UserId, SchemeId, SavedAt) VALUES (@UserId, @SchemeId, GETDATE())", con);
                    insCmd.Parameters.AddWithValue("@UserId", userId);
                    insCmd.Parameters.AddWithValue("@SchemeId", schemeId);
                    insCmd.ExecuteNonQuery();
                }
            }

            BindSchemes();
        }

        protected void btnConfirmApplyServer_Click(object sender, EventArgs e)
        {
            int schemeId = 0;
            if (hfApplySchemeId != null) int.TryParse(hfApplySchemeId.Value, out schemeId);
            if (schemeId <= 0 || Session["UserId"] == null) return;

            int userId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Applications WHERE UserId = @UserId AND SchemeId = @SchemeId", con);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@SchemeId", schemeId);
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (exists == 0)
                {
                    string appNo = "GS-APP-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    SqlCommand cmd = new SqlCommand(@"INSERT INTO Applications 
                        (ApplicationNumber, UserId, SchemeId, ApplicationDate, Status, Remarks, LastUpdatedDate)
                        VALUES (@AppNo, @UserId, @SchemeId, GETDATE(), 'Pending', 'Applied via Eligible Schemes', GETDATE())", con);
                    cmd.Parameters.AddWithValue("@AppNo", appNo);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@SchemeId", schemeId);
                    cmd.ExecuteNonQuery();

                    SqlCommand notifCmd = new SqlCommand("INSERT INTO Notifications (UserId, Title, Message, NotificationType, IsRead, CreatedAt) VALUES (@UserId, @Title, @Message, @Type, 0, GETDATE())", con);
                    notifCmd.Parameters.AddWithValue("@UserId", userId);
                    notifCmd.Parameters.AddWithValue("@Title", "Application submitted (" + appNo + ").");
                    notifCmd.Parameters.AddWithValue("@Message", "Your application has been registered successfully.");
                    notifCmd.Parameters.AddWithValue("@Type", "scheme");
                    notifCmd.ExecuteNonQuery();
                }
            }

            BindSchemes();
            if (pnlApplySuccess != null) pnlApplySuccess.Visible = true;
        }

        protected void btnCloseToast_Click(object sender, EventArgs e)
        {
            if (pnlApplySuccess != null) pnlApplySuccess.Visible = false;
        }

        public string GetApplyScript(object name, object ministry, object benefit, object id)
        {
            string n = (name ?? "").ToString().Replace("'", "\\'").Replace("\"", "");
            string m = (ministry ?? "").ToString().Replace("'", "\\'").Replace("\"", "");
            string b = (benefit ?? "").ToString().Replace("'", "\\'").Replace("\"", "");
            return "return openApplyModal('" + n + "', '" + m + "', '" + b + "', " + id + ", this);";
        }
    }
}
