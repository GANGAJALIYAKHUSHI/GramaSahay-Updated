using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class AdminSchemeDetails : Page
    {
        protected Literal litBreadcrumbName;
        protected Literal litCategoryBadge;
        protected Literal litSchemeName;
        protected Literal litMinistry;
        protected Literal litSchemeCode;
        protected Literal litBenefitAmount;
        protected Literal litMaxIncome;
        protected Literal litAgeRange;
        protected Literal litBeneficiaryCount;
        protected Literal litDescription;
        protected Literal litMinistryFull;
        protected Literal litOccupations;
        protected Literal litMinAge;
        protected Literal litMaxAge;
        protected Literal litIncomeCeiling;
        protected Repeater rptDocuments;
        protected Repeater rptRecentApplicants;
        protected DropDownList ddlSchemeStatus;
        protected TextBox txtAdminRemarks;
        protected Panel pnlStatusSuccess;
        protected HyperLink lnkEditScheme;

        private int SchemeId
        {
            get
            {
                if (int.TryParse(Request.QueryString["id"], out int id))
                    return id;
                return 1;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                string id = Request.QueryString["id"] ?? "1";
                Response.Redirect("Login.aspx?returnUrl=AdminSchemeDetails.aspx%3Fid%3D" + id);
                return;
            }

            if (!IsPostBack)
            {
                LoadSchemeDetails();
            }
        }

        private void LoadSchemeDetails()
        {
            var docs = new List<string>();
            var applicants = new List<CitizenUser>();
            int appCount = 0;

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"SELECT s.SchemeId, s.SchemeName, s.Ministry, c.CategoryName, c.IconClass,
                                                  s.BenefitDescription, s.DetailedDescription, s.MaxIncomeLimit, s.MinAge, s.MaxAge,
                                                  s.EligibleOccupations, s.IsActive
                                                  FROM Schemes s INNER JOIN Categories c ON s.CategoryId = c.CategoryId
                                                  WHERE s.SchemeId = @SchemeId", con);
                cmd.Parameters.AddWithValue("@SchemeId", SchemeId);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string name = dr["SchemeName"].ToString();
                    string ministry = dr["Ministry"].ToString();
                    string cat = dr["CategoryName"].ToString();
                    string iconClass = dr["IconClass"] != DBNull.Value ? dr["IconClass"].ToString() : "badge-agri";
                    if (iconClass == "badge-education") iconClass = "badge-edu";
                    if (iconClass == "badge-employment") iconClass = "badge-emp";

                    decimal maxInc = dr["MaxIncomeLimit"] != DBNull.Value ? Convert.ToDecimal(dr["MaxIncomeLimit"]) : 0;
                    int minAge = dr["MinAge"] != DBNull.Value ? Convert.ToInt32(dr["MinAge"]) : 18;
                    int maxAge = dr["MaxAge"] != DBNull.Value ? Convert.ToInt32(dr["MaxAge"]) : 65;

                    if (litBreadcrumbName != null) litBreadcrumbName.Text = name;
                    if (litSchemeName != null) litSchemeName.Text = name;
                    if (litMinistry != null) litMinistry.Text = ministry;
                    if (litMinistryFull != null) litMinistryFull.Text = ministry;
                    if (litSchemeCode != null) litSchemeCode.Text = $"#SCH-{SchemeId:D3}";
                    if (litCategoryBadge != null) litCategoryBadge.Text = $"<span class='scheme-cat-badge {iconClass}'>{cat}</span>";
                    if (litBenefitAmount != null) litBenefitAmount.Text = dr["BenefitDescription"].ToString();
                    if (litMaxIncome != null) litMaxIncome.Text = $"&#8377;{maxInc:N0}";
                    if (litIncomeCeiling != null) litIncomeCeiling.Text = $"&#8377;{maxInc:N0} per annum";
                    if (litAgeRange != null) litAgeRange.Text = $"{minAge}&ndash;{maxAge} Years";
                    if (litMinAge != null) litMinAge.Text = $"{minAge} Years";
                    if (litMaxAge != null) litMaxAge.Text = $"{maxAge} Years";
                    if (litDescription != null) litDescription.Text = dr["DetailedDescription"].ToString();
                    if (litOccupations != null) litOccupations.Text = dr["EligibleOccupations"] != DBNull.Value ? dr["EligibleOccupations"].ToString() : "All";
                    if (lnkEditScheme != null) lnkEditScheme.NavigateUrl = $"AdminAddScheme.aspx?edit={SchemeId}";

                    bool isActive = Convert.ToBoolean(dr["IsActive"]);
                    if (ddlSchemeStatus != null && ddlSchemeStatus.Items.FindByValue(isActive ? "Active" : "Inactive") != null)
                        ddlSchemeStatus.SelectedValue = isActive ? "Active" : "Inactive";
                }
                dr.Close();

                SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM Applications WHERE SchemeId = @SchemeId", con);
                countCmd.Parameters.AddWithValue("@SchemeId", SchemeId);
                appCount = Convert.ToInt32(countCmd.ExecuteScalar());
                if (litBeneficiaryCount != null) litBeneficiaryCount.Text = appCount.ToString();

                SqlCommand docCmd = new SqlCommand("SELECT DocumentName FROM SchemeRequiredDocuments WHERE SchemeId = @SchemeId", con);
                docCmd.Parameters.AddWithValue("@SchemeId", SchemeId);
                SqlDataReader ddr = docCmd.ExecuteReader();
                while (ddr.Read())
                {
                    docs.Add(ddr["DocumentName"].ToString());
                }
                ddr.Close();

                SqlCommand appCmd = new SqlCommand(@"SELECT TOP 5 u.UserId, u.FullName, u.Email, u.State, a.Status, a.ApplicationDate
                                                     FROM Applications a INNER JOIN Users u ON a.UserId = u.UserId
                                                     WHERE a.SchemeId = @SchemeId ORDER BY a.ApplicationDate DESC", con);
                appCmd.Parameters.AddWithValue("@SchemeId", SchemeId);
                SqlDataReader adr = appCmd.ExecuteReader();
                while (adr.Read())
                {
                    string fn = adr["FullName"].ToString();
                    var parts = fn.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string initials = parts.Length > 1 ? (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpper() : fn.Substring(0, 1).ToUpper();

                    applicants.Add(new CitizenUser
                    {
                        Id = Convert.ToInt32(adr["UserId"]),
                        Initials = initials,
                        FullName = fn,
                        Email = adr["Email"].ToString(),
                        State = adr["State"].ToString(),
                        Status = adr["Status"].ToString(),
                        RegisteredDate = Convert.ToDateTime(adr["ApplicationDate"]).ToString("dd MMM yyyy")
                    });
                }
                adr.Close();
            }

            if (rptDocuments != null)
            {
                rptDocuments.DataSource = docs;
                rptDocuments.DataBind();
            }

            if (rptRecentApplicants != null)
            {
                rptRecentApplicants.DataSource = applicants;
                rptRecentApplicants.DataBind();
            }
        }

        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            bool isActive = ddlSchemeStatus == null || ddlSchemeStatus.SelectedValue == "Active";
            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Schemes SET IsActive = @IsActive WHERE SchemeId = @SchemeId", con);
                cmd.Parameters.AddWithValue("@IsActive", isActive);
                cmd.Parameters.AddWithValue("@SchemeId", SchemeId);
                cmd.ExecuteNonQuery();
            }

            if (pnlStatusSuccess != null) pnlStatusSuccess.Visible = true;
            LoadSchemeDetails();
        }
    }
}
