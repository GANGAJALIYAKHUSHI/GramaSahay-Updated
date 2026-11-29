using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class SchemeDetails : Page
    {
        protected HtmlGenericControl badgeCategory;
        protected Literal litSchemeName;
        protected Literal litMinistry;
        protected Literal litDescription;
        protected Literal litBenefit;
        protected Literal litMinAge;
        protected Literal litMaxAge;
        protected Literal litMaxIncome;
        protected Literal litOccupations;
        protected Button btnApplyOnline;
        protected Panel pnlApplySuccess;

        private int SchemeId
        {
            get
            {
                int id = 1;
                if (!string.IsNullOrEmpty(Request.QueryString["id"]))
                {
                    int.TryParse(Request.QueryString["id"], out id);
                }
                return id > 0 ? id : 1;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=SchemeDetails.aspx%3Fid%3D" + SchemeId);
                return;
            }

            if (!IsPostBack)
            {
                LoadSchemeDetails();
            }
        }

        private void LoadSchemeDetails()
        {
            int userId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.SchemeId, s.SchemeName, s.Ministry, c.CategoryName, s.BenefitDescription, 
                                 s.DetailedDescription, s.MaxIncomeLimit, s.MinAge, s.MaxAge, s.EligibleOccupations
                                 FROM Schemes s
                                 INNER JOIN Categories c ON s.CategoryId = c.CategoryId
                                 WHERE s.SchemeId = @SchemeId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SchemeId", SchemeId);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    if (litSchemeName != null) litSchemeName.Text = dr["SchemeName"].ToString();
                    if (litMinistry != null) litMinistry.Text = dr["Ministry"].ToString();
                    if (litDescription != null) litDescription.Text = dr["DetailedDescription"].ToString();
                    if (litBenefit != null) litBenefit.Text = dr["BenefitDescription"].ToString();
                    if (litMinAge != null) litMinAge.Text = (dr["MinAge"] != DBNull.Value ? dr["MinAge"].ToString() : "18") + " years";
                    if (litMaxAge != null) litMaxAge.Text = (dr["MaxAge"] != DBNull.Value ? dr["MaxAge"].ToString() : "65") + " years";
                    decimal maxInc = dr["MaxIncomeLimit"] != DBNull.Value ? Convert.ToDecimal(dr["MaxIncomeLimit"]) : 0;
                    if (litMaxIncome != null) litMaxIncome.Text = $"&#8377;{maxInc:N0}";
                    if (litOccupations != null) litOccupations.Text = dr["EligibleOccupations"] != DBNull.Value ? dr["EligibleOccupations"].ToString() : "All";
                    if (badgeCategory != null) badgeCategory.InnerText = dr["CategoryName"].ToString();
                }
                dr.Close();

                // Check if already applied
                SqlCommand appCmd = new SqlCommand("SELECT COUNT(*) FROM Applications WHERE UserId = @UserId AND SchemeId = @SchemeId", con);
                appCmd.Parameters.AddWithValue("@UserId", userId);
                appCmd.Parameters.AddWithValue("@SchemeId", SchemeId);
                int applied = Convert.ToInt32(appCmd.ExecuteScalar());
                if (applied > 0 && btnApplyOnline != null)
                {
                    btnApplyOnline.Text = "Already Applied";
                    btnApplyOnline.Enabled = false;
                }
            }
        }

        protected void btnApplyOnline_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) return;
            int userId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Applications WHERE UserId = @UserId AND SchemeId = @SchemeId", con);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@SchemeId", SchemeId);
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (exists == 0)
                {
                    string appNo = "GS-APP-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    SqlCommand cmd = new SqlCommand(@"INSERT INTO Applications 
                        (ApplicationNumber, UserId, SchemeId, ApplicationDate, Status, Remarks, LastUpdatedDate)
                        VALUES (@AppNo, @UserId, @SchemeId, GETDATE(), 'Pending', 'Submitted online via GramSahay', GETDATE())", con);
                    cmd.Parameters.AddWithValue("@AppNo", appNo);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@SchemeId", SchemeId);
                    cmd.ExecuteNonQuery();

                    SqlCommand notifCmd = new SqlCommand("INSERT INTO Notifications (UserId, Title, Message, NotificationType, IsRead, CreatedAt) VALUES (@UserId, @Title, @Message, @Type, 0, GETDATE())", con);
                    notifCmd.Parameters.AddWithValue("@UserId", userId);
                    notifCmd.Parameters.AddWithValue("@Title", "Application submitted (" + appNo + ").");
                    notifCmd.Parameters.AddWithValue("@Message", "Your scheme application has been received and is under review.");
                    notifCmd.Parameters.AddWithValue("@Type", "scheme");
                    notifCmd.ExecuteNonQuery();
                }
            }

            if (btnApplyOnline != null)
            {
                btnApplyOnline.Text = "Already Applied";
                btnApplyOnline.Enabled = false;
            }
            if (pnlApplySuccess != null) pnlApplySuccess.Visible = true;
        }
    }
}
