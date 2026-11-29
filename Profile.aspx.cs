using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class Profile : Page
    {
        // Hero controls
        protected Literal litAvatarInitials;
        protected Literal litHeroName;
        protected Literal litHeroEmail;
        protected Panel pnlProfileSuccess;

        // Details card
        protected Literal litCompletionPercent;
        protected HtmlGenericControl barCompletion;
        protected Literal litFullName;
        protected Literal litEmail;
        protected Literal litMobile;
        protected Literal litAge;
        protected Literal litGender;
        protected Literal litState;
        protected Literal litDistrict;
        protected Literal litOccupation;
        protected Literal litAnnualIncome;
        protected Literal litCaste;

        // Password controls
        protected Panel pnlPassSuccess;
        protected TextBox txtCurrentPass;
        protected TextBox txtNewPass;
        protected TextBox txtConfirmPass;
        protected Button btnUpdatePass;
        protected RequiredFieldValidator rfvCurrentPass;
        protected RequiredFieldValidator rfvNewPass;
        protected RequiredFieldValidator rfvConfirmPass;
        protected CompareValidator cvPass;

        // Modal controls
        protected TextBox txtEditFullName;
        protected RequiredFieldValidator rfvEditFullName;
        protected TextBox txtEditMobile;
        protected RequiredFieldValidator rfvEditMobile;
        protected RegularExpressionValidator revEditMobile;
        protected TextBox txtEditAge;
        protected RequiredFieldValidator rfvEditAge;
        protected RangeValidator rvEditAge;
        protected DropDownList ddlEditGender;
        protected TextBox txtEditState;
        protected RequiredFieldValidator rfvEditState;
        protected TextBox txtEditDistrict;
        protected RequiredFieldValidator rfvEditDistrict;
        protected DropDownList ddlEditOccupation;
        protected TextBox txtEditIncome;
        protected RequiredFieldValidator rfvEditIncome;
        protected DropDownList ddlEditCaste;
        protected Button btnSaveProfile;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=Profile.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfileData();
            }
        }

        private void LoadProfileData()
        {
            if (Session["UserId"] == null) return;
            int userId = Convert.ToInt32(Session["UserId"]);

            CitizenUser user = null;
            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT UserId, FullName, Email, MobileNumber, Age, Gender, State, District, Occupation, AnnualIncome, CasteCategory, Status, ProfileCompletionPercent, CreatedAt FROM Users WHERE UserId = @UserId", con);
                cmd.Parameters.AddWithValue("@UserId", userId);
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
                        Id = userId,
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
            }

            if (user == null) return;
            Session["User"] = user;

            if (litAvatarInitials != null) litAvatarInitials.Text = user.Initials;
            if (litHeroName != null) litHeroName.Text = user.FullName;
            if (litHeroEmail != null) litHeroEmail.Text = user.Email;

            if (litFullName != null) litFullName.Text = user.FullName;
            if (litEmail != null) litEmail.Text = user.Email;
            if (litMobile != null) litMobile.Text = user.Mobile;
            if (litAge != null) litAge.Text = user.Age.ToString();
            if (litGender != null) litGender.Text = user.Gender;
            if (litState != null) litState.Text = user.State;
            if (litDistrict != null) litDistrict.Text = user.District;
            if (litOccupation != null) litOccupation.Text = user.Occupation;
            if (litAnnualIncome != null) litAnnualIncome.Text = $"&#8377;{user.AnnualIncome:N0}";
            if (litCaste != null) litCaste.Text = user.Caste;

            int percent = user.ProfileCompletionPercent > 0 ? user.ProfileCompletionPercent : 50;
            if (litCompletionPercent != null) litCompletionPercent.Text = $"{percent}%";
            if (barCompletion != null) barCompletion.Style["width"] = $"{percent}%";

            // Fill edit form
            if (txtEditFullName != null) txtEditFullName.Text = user.FullName;
            if (txtEditMobile != null) txtEditMobile.Text = user.Mobile;
            if (txtEditAge != null) txtEditAge.Text = user.Age > 0 ? user.Age.ToString() : "25";
            if (ddlEditGender != null && ddlEditGender.Items.FindByValue(user.Gender) != null)
                ddlEditGender.SelectedValue = user.Gender;
            if (txtEditState != null) txtEditState.Text = user.State;
            if (txtEditDistrict != null) txtEditDistrict.Text = user.District;
            if (ddlEditOccupation != null && ddlEditOccupation.Items.FindByValue(user.Occupation) != null)
                ddlEditOccupation.SelectedValue = user.Occupation;
            if (txtEditIncome != null) txtEditIncome.Text = user.AnnualIncome.ToString("0");
            if (ddlEditCaste != null && ddlEditCaste.Items.FindByValue(user.Caste) != null)
                ddlEditCaste.SelectedValue = user.Caste;
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            Page.Validate("EditProfileGroup");
            if (!Page.IsValid)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "ReopenModal", "openEditProfileModal();", true);
                return;
            }

            if (Session["UserId"] == null) return;
            int userId = Convert.ToInt32(Session["UserId"]);

            string fullName = txtEditFullName.Text.Trim();
            string mobile = txtEditMobile.Text.Trim();
            int age = 25;
            int.TryParse(txtEditAge.Text.Trim(), out age);
            string gender = ddlEditGender.SelectedValue;
            string state = txtEditState.Text.Trim();
            string district = txtEditDistrict.Text.Trim();
            string occupation = ddlEditOccupation.SelectedValue;
            decimal income = 0;
            decimal.TryParse(txtEditIncome.Text.Trim(), out income);
            string caste = ddlEditCaste.SelectedValue;

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                string query = @"UPDATE Users SET 
                    FullName = @FullName,
                    MobileNumber = @MobileNumber,
                    Age = @Age,
                    Gender = @Gender,
                    State = @State,
                    District = @District,
                    Occupation = @Occupation,
                    AnnualIncome = @AnnualIncome,
                    CasteCategory = @CasteCategory,
                    ProfileCompletionPercent = 100
                    WHERE UserId = @UserId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@MobileNumber", mobile);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@State", state);
                cmd.Parameters.AddWithValue("@District", district);
                cmd.Parameters.AddWithValue("@Occupation", occupation);
                cmd.Parameters.AddWithValue("@AnnualIncome", income);
                cmd.Parameters.AddWithValue("@CasteCategory", caste);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.ExecuteNonQuery();

                SqlCommand notifCmd = new SqlCommand("INSERT INTO Notifications (UserId, Title, Message, NotificationType, IsRead, CreatedAt) VALUES (@UserId, @Title, @Message, @Type, 0, GETDATE())", con);
                notifCmd.Parameters.AddWithValue("@UserId", userId);
                notifCmd.Parameters.AddWithValue("@Title", "Profile updated successfully.");
                notifCmd.Parameters.AddWithValue("@Message", "Your citizen profile details have been updated.");
                notifCmd.Parameters.AddWithValue("@Type", "profile");
                notifCmd.ExecuteNonQuery();
            }

            LoadProfileData();
            if (pnlProfileSuccess != null) pnlProfileSuccess.Visible = true;
        }

        protected void btnUpdatePass_Click(object sender, EventArgs e)
        {
            Page.Validate("PassGroup");
            if (!Page.IsValid) return;
            if (Session["UserId"] == null) return;

            int userId = Convert.ToInt32(Session["UserId"]);
            string currentPass = txtCurrentPass.Text.Trim();
            string newPass = txtNewPass.Text.Trim();

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE UserId = @UserId AND Password = @CurrentPass", con);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@CurrentPass", currentPass);
                int match = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (match > 0)
                {
                    SqlCommand updateCmd = new SqlCommand("UPDATE Users SET Password = @NewPass WHERE UserId = @UserId", con);
                    updateCmd.Parameters.AddWithValue("@NewPass", newPass);
                    updateCmd.Parameters.AddWithValue("@UserId", userId);
                    updateCmd.ExecuteNonQuery();

                    if (pnlPassSuccess != null) pnlPassSuccess.Visible = true;
                }
            }
        }
    }
}
