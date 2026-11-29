using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class AdminUserProfile : Page
    {
        protected Literal litBreadcrumbName;
        protected Literal litAvatarHtml;
        protected Literal litFullName;
        protected Literal litStatusBadge;
        protected Literal litCitizenCode;
        protected Literal litOccupation;
        protected Literal litLocation;
        protected Literal litRegDate;
        protected Literal litEligibleCount;
        protected Literal litApplicationsCount;
        protected Literal litAnnualIncome;
        protected Literal litProfileCompletion;
        protected Literal litDetailName;
        protected Literal litDetailEmail;
        protected Literal litDetailMobile;
        protected Literal litDetailAgeGender;
        protected Literal litDetailCaste;
        protected Literal litDetailOccupation;
        protected Literal litDetailState;
        protected Literal litDetailDistrict;
        protected Literal litDetailIncome;
        protected Repeater rptEligibleSchemes;
        protected Panel pnlSuccess;
        protected DropDownList ddlUserStatus;
        protected TextBox txtAdminNotes;
        protected Button btnSaveStatus;

        private int UserId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                    return id;
                return 2; // Default to Sunita Devi (Id = 2) if not specified
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                string id = Request.QueryString["id"] ?? "2";
                Response.Redirect("Login.aspx?returnUrl=AdminUserProfile.aspx%3Fid%3D" + id);
                return;
            }

            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            CitizenUser user = null;
            int appCount = 0;
            var schemes = new List<Scheme>();

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT UserId, FullName, Email, MobileNumber, Age, Gender, State, District, Occupation, AnnualIncome, CasteCategory, Status, ProfileCompletionPercent, CreatedAt FROM Users WHERE UserId = @UserId", con);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string fullName = dr["FullName"].ToString();
                    var parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string initials = parts.Length > 1
                        ? (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpper()
                        : fullName.Substring(0, 1).ToUpper();

                    user = new CitizenUser
                    {
                        Id = Convert.ToInt32(dr["UserId"]),
                        Initials = initials,
                        FullName = fullName,
                        Email = dr["Email"].ToString(),
                        Mobile = dr["MobileNumber"].ToString(),
                        Age = Convert.ToInt32(dr["Age"]),
                        Gender = dr["Gender"].ToString(),
                        State = dr["State"].ToString(),
                        District = dr["District"].ToString(),
                        Occupation = dr["Occupation"].ToString(),
                        AnnualIncome = Convert.ToDecimal(dr["AnnualIncome"]),
                        Caste = dr["CasteCategory"].ToString(),
                        Status = dr["Status"].ToString(),
                        ProfileCompletionPercent = Convert.ToInt32(dr["ProfileCompletionPercent"]),
                        RegisteredDate = Convert.ToDateTime(dr["CreatedAt"]).ToString("dd MMM yyyy")
                    };
                }
                dr.Close();

                if (user == null) return;

                SqlCommand appCmd = new SqlCommand("SELECT COUNT(*) FROM Applications WHERE UserId = @UserId", con);
                appCmd.Parameters.AddWithValue("@UserId", user.Id);
                appCount = Convert.ToInt32(appCmd.ExecuteScalar());

                SqlCommand schCmd = new SqlCommand(@"SELECT s.SchemeId, s.SchemeName, s.Ministry, c.CategoryName, c.IconClass, s.BenefitDescription
                                                     FROM Schemes s INNER JOIN Categories c ON s.CategoryId = c.CategoryId
                                                     WHERE s.IsActive = 1 AND (s.MaxIncomeLimit IS NULL OR s.MaxIncomeLimit >= @Income) AND (s.MinAge IS NULL OR s.MinAge <= @Age) AND (s.MaxAge IS NULL OR s.MaxAge >= @Age)", con);
                schCmd.Parameters.AddWithValue("@Income", user.AnnualIncome);
                schCmd.Parameters.AddWithValue("@Age", user.Age);
                SqlDataReader sdr = schCmd.ExecuteReader();
                while (sdr.Read())
                {
                    string iconClass = sdr["IconClass"] != DBNull.Value ? sdr["IconClass"].ToString() : "badge-agri";
                    if (iconClass == "badge-education") iconClass = "badge-edu";
                    if (iconClass == "badge-employment") iconClass = "badge-emp";

                    schemes.Add(new Scheme
                    {
                        Id = Convert.ToInt32(sdr["SchemeId"]),
                        Name = sdr["SchemeName"].ToString(),
                        Ministry = sdr["Ministry"].ToString(),
                        Category = sdr["CategoryName"].ToString(),
                        CategoryCssClass = iconClass,
                        Benefit = sdr["BenefitDescription"].ToString()
                    });
                }
                sdr.Close();
            }

            litBreadcrumbName.Text = user.FullName;
            litFullName.Text = user.FullName;
            litCitizenCode.Text = $"GS-CIT-2024-{user.Id:D3}";
            litOccupation.Text = user.Occupation;
            litLocation.Text = $"{user.District}, {user.State}";
            litRegDate.Text = user.RegisteredDate;

            string statusLower = user.Status.ToLower();
            litStatusBadge.Text = $"<span class=\"status-badge status-{statusLower}\">{user.Status}</span>";
            litAvatarHtml.Text = user.Initials;

            litEligibleCount.Text = schemes.Count.ToString();
            litApplicationsCount.Text = appCount.ToString();
            litAnnualIncome.Text = $"&#8377;{user.AnnualIncome:N0}";
            litProfileCompletion.Text = $"{user.ProfileCompletionPercent}%";

            litDetailName.Text = user.FullName;
            litDetailEmail.Text = user.Email;
            litDetailMobile.Text = $"+91 {user.Mobile}";
            litDetailAgeGender.Text = $"{user.Age} Years &bull; {user.Gender}";
            litDetailCaste.Text = user.Caste;
            litDetailOccupation.Text = user.Occupation;
            litDetailState.Text = user.State;
            litDetailDistrict.Text = user.District;
            litDetailIncome.Text = $"&#8377;{user.AnnualIncome:N0} / year";

            if (ddlUserStatus.Items.FindByValue(user.Status) != null)
            {
                ddlUserStatus.SelectedValue = user.Status;
            }

            rptEligibleSchemes.DataSource = schemes;
            rptEligibleSchemes.DataBind();
        }

        protected void btnSaveStatus_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Users SET Status = @Status WHERE UserId = @UserId", con);
                cmd.Parameters.AddWithValue("@Status", ddlUserStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.ExecuteNonQuery();
            }
            pnlSuccess.Visible = true;
            LoadUserProfile();
        }
    }
}
