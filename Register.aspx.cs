using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class Register : Page
    {
        protected Panel pnlError;
        protected Literal litError;
        protected TextBox txtFullName;
        protected TextBox txtEmail;
        protected TextBox txtMobile;
        protected DropDownList ddlState;
        protected RadioButton rbMale;
        protected RadioButton rbFemale;
        protected TextBox txtPassword;
        protected TextBox txtConfirmPassword;
        protected CheckBox chkTerms;
        protected Button btnCreateAccount;

        protected RequiredFieldValidator rfvFullName;
        protected RequiredFieldValidator rfvEmail;
        protected RegularExpressionValidator revEmail;
        protected RequiredFieldValidator rfvMobile;
        protected RegularExpressionValidator revMobile;
        protected RequiredFieldValidator rfvPassword;
        protected RequiredFieldValidator rfvConfirmPassword;
        protected CompareValidator cvPassword;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string fullName = txtFullName != null ? txtFullName.Text.Trim() : "";
            string email = txtEmail != null ? txtEmail.Text.Trim() : "";
            string mobile = txtMobile != null ? txtMobile.Text.Trim() : "";
            string state = ddlState != null ? ddlState.SelectedValue : "Uttar Pradesh";
            string gender = (rbFemale != null && rbFemale.Checked) ? "Female" : "Male";
            string password = txtPassword != null ? txtPassword.Text.Trim() : "";

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                if (pnlError != null) pnlError.Visible = true;
                if (litError != null) litError.Text = "Please fill all required fields.";
                return;
            }

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                // Check if email already exists
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", con);
                checkCmd.Parameters.AddWithValue("@Email", email);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    if (pnlError != null) pnlError.Visible = true;
                    if (litError != null) litError.Text = "This email is already registered. Please login instead.";
                    return;
                }

                // Insert new citizen user
                string insertQuery = @"INSERT INTO Users 
                    (FullName, Email, Password, MobileNumber, Age, Gender, State, District, Occupation, AnnualIncome, CasteCategory, Role, Status, ProfileCompletionPercent, CreatedAt)
                    VALUES 
                    (@FullName, @Email, @Password, @MobileNumber, @Age, @Gender, @State, @District, @Occupation, @AnnualIncome, @CasteCategory, @Role, @Status, @ProfileCompletionPercent, GETDATE());
                    SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@MobileNumber", string.IsNullOrEmpty(mobile) ? "9876543210" : mobile);
                cmd.Parameters.AddWithValue("@Age", 25);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@State", state);
                cmd.Parameters.AddWithValue("@District", "Not Set");
                cmd.Parameters.AddWithValue("@Occupation", "Farmer");
                cmd.Parameters.AddWithValue("@AnnualIncome", 100000);
                cmd.Parameters.AddWithValue("@CasteCategory", "General");
                cmd.Parameters.AddWithValue("@Role", "Citizen");
                cmd.Parameters.AddWithValue("@Status", "Active");
                cmd.Parameters.AddWithValue("@ProfileCompletionPercent", 50);

                int newUserId = Convert.ToInt32(cmd.ExecuteScalar());

                // Add welcome notification
                SqlCommand notifCmd = new SqlCommand("INSERT INTO Notifications (UserId, Title, Message, NotificationType, IsRead, CreatedAt) VALUES (@UserId, @Title, @Message, @Type, 0, GETDATE())", con);
                notifCmd.Parameters.AddWithValue("@UserId", newUserId);
                notifCmd.Parameters.AddWithValue("@Title", "Welcome to GramSahay! Complete your profile to check scheme eligibility.");
                notifCmd.Parameters.AddWithValue("@Message", "Your citizen account has been created successfully.");
                notifCmd.Parameters.AddWithValue("@Type", "profile");
                notifCmd.ExecuteNonQuery();

                var parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string initials = parts.Length > 1
                    ? (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpper()
                    : fullName.Substring(0, 1).ToUpper();

                var newUser = new CitizenUser
                {
                    Id = newUserId,
                    Initials = initials,
                    FullName = fullName,
                    Email = email,
                    Mobile = string.IsNullOrEmpty(mobile) ? "9876543210" : mobile,
                    State = state,
                    District = "Not Set",
                    Age = 25,
                    Gender = gender,
                    Occupation = "Farmer",
                    AnnualIncome = 100000,
                    Caste = "General",
                    RegisteredDate = DateTime.Now.ToString("dd MMM yyyy"),
                    Status = "Active",
                    Password = password,
                    ProfileCompletionPercent = 50
                };

                Session["UserId"] = newUserId;
                Session["Role"] = "User";
                Session["User"] = newUser;
            }

            string returnUrl = Request.QueryString["returnUrl"];
            if (!string.IsNullOrEmpty(returnUrl))
            {
                Response.Redirect(returnUrl);
            }
            else
            {
                Response.Redirect("Dashboard.aspx");
            }
        }
    }
}
