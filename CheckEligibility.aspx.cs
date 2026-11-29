using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class CheckEligibility : Page
    {
        protected HtmlGenericControl step1Indicator;
        protected HtmlGenericControl step2Indicator;
        protected HtmlGenericControl step3Indicator;
        protected HtmlGenericControl line1;
        protected HtmlGenericControl line2;
        protected Literal litBubble1;
        protected Literal litBubble2;
        protected Literal litBubble3;
        protected MultiView mvEligibility;
        protected View viewPersonal;
        protected View viewFinancial;
        protected View viewDocs;
        protected TextBox txtAge;
        protected DropDownList ddlGender;
        protected DropDownList ddlOccupation;
        protected DropDownList ddlState;
        protected DropDownList ddlCaste;
        protected Button btnNextToFinancial;
        protected TextBox txtIncome;
        protected RadioButton rbLandYes;
        protected RadioButton rbLandNo;
        protected RadioButton rbAPL;
        protected RadioButton rbBPL;
        protected RadioButton rbAAY;
        protected RadioButton rbNone;
        protected Button btnBackToPersonal;
        protected Button btnNextToDocs;
        protected CheckBox chkAadhaar;
        protected CheckBox chkPAN;
        protected CheckBox chkVoter;
        protected CheckBox chkRation;
        protected CheckBox chkIncome;
        protected CheckBox chkCaste;
        protected CheckBox chkLand;
        protected CheckBox chkBank;
        protected Button btnBackToFinancial;
        protected Button btnCheckEligibilitySubmit;

        protected RequiredFieldValidator rfvAge;
        protected RangeValidator rvAge;
        protected RequiredFieldValidator rfvIncome;
        protected RangeValidator rvIncome;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=CheckEligibility.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserDefaults();

                if (Request.QueryString["step"] == "2")
                    ShowStep2();
                else if (Request.QueryString["step"] == "3")
                    ShowStep3();
                else
                    ShowStep1();
            }
        }

        private void LoadUserDefaults()
        {
            if (Session["UserId"] == null) return;
            int userId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT Age, Gender, Occupation, State, CasteCategory, AnnualIncome FROM Users WHERE UserId = @UserId", con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    int age = Convert.ToInt32(dr["Age"]);
                    if (age > 0 && txtAge != null) txtAge.Text = age.ToString();
                    if (ddlGender != null && ddlGender.Items.FindByValue(dr["Gender"].ToString()) != null)
                        ddlGender.SelectedValue = dr["Gender"].ToString();
                    if (ddlOccupation != null && ddlOccupation.Items.FindByValue(dr["Occupation"].ToString()) != null)
                        ddlOccupation.SelectedValue = dr["Occupation"].ToString();
                    if (ddlState != null && ddlState.Items.FindByValue(dr["State"].ToString()) != null)
                        ddlState.SelectedValue = dr["State"].ToString();
                    if (ddlCaste != null && ddlCaste.Items.FindByValue(dr["CasteCategory"].ToString()) != null)
                        ddlCaste.SelectedValue = dr["CasteCategory"].ToString();
                    decimal inc = Convert.ToDecimal(dr["AnnualIncome"]);
                    if (inc > 0 && txtIncome != null) txtIncome.Text = inc.ToString("0");
                }
                dr.Close();
            }
        }

        private void ShowStep1()
        {
            if (mvEligibility != null) mvEligibility.ActiveViewIndex = 0;
            if (step1Indicator != null) step1Indicator.Attributes["class"] = "elig-step active";
            if (step2Indicator != null) step2Indicator.Attributes["class"] = "elig-step";
            if (step3Indicator != null) step3Indicator.Attributes["class"] = "elig-step";
            if (line1 != null) line1.Attributes["class"] = "elig-step-line";
            if (line2 != null) line2.Attributes["class"] = "elig-step-line";
            if (litBubble1 != null) litBubble1.Text = "1";
            if (litBubble2 != null) litBubble2.Text = "2";
            if (litBubble3 != null) litBubble3.Text = "3";
        }

        private void ShowStep2()
        {
            if (mvEligibility != null) mvEligibility.ActiveViewIndex = 1;
            if (step1Indicator != null) step1Indicator.Attributes["class"] = "elig-step completed";
            if (step2Indicator != null) step2Indicator.Attributes["class"] = "elig-step active";
            if (step3Indicator != null) step3Indicator.Attributes["class"] = "elig-step";
            if (line1 != null) line1.Attributes["class"] = "elig-step-line active";
            if (line2 != null) line2.Attributes["class"] = "elig-step-line";
            if (litBubble1 != null) litBubble1.Text = "✓";
            if (litBubble2 != null) litBubble2.Text = "2";
            if (litBubble3 != null) litBubble3.Text = "3";
        }

        private void ShowStep3()
        {
            if (mvEligibility != null) mvEligibility.ActiveViewIndex = 2;
            if (step1Indicator != null) step1Indicator.Attributes["class"] = "elig-step completed";
            if (step2Indicator != null) step2Indicator.Attributes["class"] = "elig-step completed";
            if (step3Indicator != null) step3Indicator.Attributes["class"] = "elig-step active";
            if (line1 != null) line1.Attributes["class"] = "elig-step-line active";
            if (line2 != null) line2.Attributes["class"] = "elig-step-line active";
            if (litBubble1 != null) litBubble1.Text = "✓";
            if (litBubble2 != null) litBubble2.Text = "✓";
            if (litBubble3 != null) litBubble3.Text = "3";
        }

        protected void btnNextToFinancial_Click(object sender, EventArgs e)
        {
            Page.Validate("Step1EligGroup");
            if (Page.IsValid)
            {
                ShowStep2();
            }
        }

        protected void btnBackToPersonal_Click(object sender, EventArgs e)
        {
            ShowStep1();
        }

        protected void btnNextToDocs_Click(object sender, EventArgs e)
        {
            Page.Validate("Step2EligGroup");
            if (Page.IsValid)
            {
                ShowStep3();
            }
        }

        protected void btnBackToFinancial_Click(object sender, EventArgs e)
        {
            ShowStep2();
        }

        protected void btnCheckEligibilitySubmit_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                int age = 25;
                int.TryParse(txtAge != null ? txtAge.Text.Trim() : "25", out age);
                string gender = ddlGender != null ? ddlGender.SelectedValue : "Male";
                string occupation = ddlOccupation != null ? ddlOccupation.SelectedValue : "Farmer";
                string state = ddlState != null ? ddlState.SelectedValue : "Uttar Pradesh";
                string caste = ddlCaste != null ? ddlCaste.SelectedValue : "General";
                decimal income = 100000;
                decimal.TryParse(txtIncome != null ? txtIncome.Text.Trim() : "100000", out income);

                string rationType = "None";
                if (rbAPL != null && rbAPL.Checked) rationType = "APL";
                else if (rbBPL != null && rbBPL.Checked) rationType = "BPL";
                else if (rbAAY != null && rbAAY.Checked) rationType = "AAY";

                using (SqlConnection con = DataStore.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"UPDATE Users SET 
                        Age = @Age, Gender = @Gender, Occupation = @Occupation, 
                        State = @State, CasteCategory = @Caste, AnnualIncome = @Income, 
                        RationCardType = @RationCardType, ProfileCompletionPercent = 100 
                        WHERE UserId = @UserId", con);
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@Occupation", occupation);
                    cmd.Parameters.AddWithValue("@State", state);
                    cmd.Parameters.AddWithValue("@Caste", caste);
                    cmd.Parameters.AddWithValue("@Income", income);
                    cmd.Parameters.AddWithValue("@RationCardType", rationType);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.ExecuteNonQuery();

                    SqlCommand cmdElig = new SqlCommand("SELECT COUNT(*) FROM Schemes WHERE IsActive = 1 AND (MaxIncomeLimit IS NULL OR MaxIncomeLimit >= @Income) AND (MinAge IS NULL OR MinAge <= @Age) AND (MaxAge IS NULL OR MaxAge >= @Age)", con);
                    cmdElig.Parameters.AddWithValue("@Income", income);
                    cmdElig.Parameters.AddWithValue("@Age", age);
                    int matchCount = Convert.ToInt32(cmdElig.ExecuteScalar());

                    SqlCommand notifCmd = new SqlCommand("INSERT INTO Notifications (UserId, Title, Message, NotificationType, IsRead, CreatedAt) VALUES (@UserId, @Title, @Message, @Type, 0, GETDATE())", con);
                    notifCmd.Parameters.AddWithValue("@UserId", userId);
                    notifCmd.Parameters.AddWithValue("@Title", $"Your eligibility check is complete. {matchCount} schemes found.");
                    notifCmd.Parameters.AddWithValue("@Message", "Based on your updated profile, matching schemes are ready.");
                    notifCmd.Parameters.AddWithValue("@Type", "check");
                    notifCmd.ExecuteNonQuery();
                }

                var user = Session["User"] as CitizenUser;
                if (user != null)
                {
                    user.Age = age;
                    user.Gender = gender;
                    user.Occupation = occupation;
                    user.State = state;
                    user.Caste = caste;
                    user.AnnualIncome = income;
                    user.ProfileCompletionPercent = 100;
                    Session["User"] = user;
                }
            }

            Response.Redirect("EligibleSchemes.aspx?eligible=1");
        }
    }
}
