using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class Login : Page
    {
        protected TextBox txtEmail;
        protected TextBox txtPassword;
        protected Button btnLogin;
        protected Panel pnlLoginNotice;
        protected Literal litNoticeText;
        protected Panel pnlLoginError;
        protected Literal litErrorText;
        protected RequiredFieldValidator rfvEmail;
        protected RegularExpressionValidator revEmail;
        protected RequiredFieldValidator rfvPassword;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["action"] == "logout")
                {
                    Session.Clear();
                    Session.Abandon();
                }

                string returnUrl = Request.QueryString["returnUrl"];
                if (!string.IsNullOrEmpty(returnUrl) && pnlLoginNotice != null)
                {
                    pnlLoginNotice.Visible = true;
                    if (litNoticeText != null)
                    {
                        string lower = returnUrl.ToLower();
                        if (lower.Contains("eligibleschemes") || lower.Contains("schemedetails"))
                        {
                            litNoticeText.Text = "Please login first to browse and apply for government welfare schemes.";
                        }
                        else if (lower.Contains("checkeligibility"))
                        {
                            litNoticeText.Text = "Please login first to check your scheme eligibility and view personalized welfare benefits.";
                        }
                        else
                        {
                            litNoticeText.Text = "Please login to your citizen account to access this page.";
                        }
                    }
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmail != null ? txtEmail.Text.Trim() : "";
            string password = txtPassword != null ? txtPassword.Text.Trim() : "";

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                string query = "SELECT UserId, FullName, Email, MobileNumber, Age, Gender, State, District, Occupation, AnnualIncome, CasteCategory, Role, Status, ProfileCompletionPercent, CreatedAt FROM Users WHERE Email = @Email AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string status = dr["Status"].ToString();
                    if (status == "Inactive")
                    {
                        dr.Close();
                        if (pnlLoginError != null) pnlLoginError.Visible = true;
                        if (litErrorText != null) litErrorText.Text = "Your account is inactive. Please contact administrator.";
                        return;
                    }

                    int userId = Convert.ToInt32(dr["UserId"]);
                    string fullName = dr["FullName"].ToString();
                    string role = dr["Role"].ToString();

                    var parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    string initials = parts.Length > 1
                        ? (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpper()
                        : fullName.Substring(0, 1).ToUpper();

                    var user = new CitizenUser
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
                        Status = status,
                        ProfileCompletionPercent = Convert.ToInt32(dr["ProfileCompletionPercent"]),
                        RegisteredDate = Convert.ToDateTime(dr["CreatedAt"]).ToString("dd MMM yyyy")
                    };
                    dr.Close();

                    Session["UserId"] = userId;
                    Session["User"] = user;

                    string returnUrl = Request.QueryString["returnUrl"];
                    if (role == "Admin")
                    {
                        Session["Role"] = "Admin";
                        if (!string.IsNullOrEmpty(returnUrl))
                            Response.Redirect(returnUrl);
                        else
                            Response.Redirect("AdminDashboard.aspx");
                    }
                    else
                    {
                        Session["Role"] = "User";
                        if (!string.IsNullOrEmpty(returnUrl))
                            Response.Redirect(returnUrl);
                        else
                            Response.Redirect("Dashboard.aspx");
                    }
                }
                else
                {
                    dr.Close();
                    if (pnlLoginError != null) pnlLoginError.Visible = true;
                    if (litErrorText != null) litErrorText.Text = "Invalid email or password. Please register first if you don't have an account.";
                }
            }
        }
    }
}
