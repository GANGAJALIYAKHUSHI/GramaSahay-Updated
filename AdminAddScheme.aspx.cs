using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class AdminAddScheme : Page
    {
        protected Literal litFormTitle;
        protected Panel pnlSuccess;
        protected TextBox txtName;
        protected TextBox txtMinistry;
        protected TextBox txtCategory;
        protected TextBox txtMaxIncome;
        protected TextBox txtMinAge;
        protected TextBox txtMaxAge;
        protected TextBox txtBenefit;
        protected TextBox txtDescription;
        protected Button btnSaveScheme;

        protected RequiredFieldValidator rfvName;
        protected RequiredFieldValidator rfvMinistry;
        protected RequiredFieldValidator rfvCategory;
        protected RequiredFieldValidator rfvMaxIncome;
        protected RangeValidator rvMaxIncome;
        protected RequiredFieldValidator rfvMinAge;
        protected RangeValidator rvMinAge;
        protected RequiredFieldValidator rfvMaxAge;
        protected RangeValidator rvMaxAge;
        protected RequiredFieldValidator rfvBenefit;
        protected RequiredFieldValidator rfvDescription;

        private int EditId
        {
            get
            {
                if (Request.QueryString["edit"] != null && int.TryParse(Request.QueryString["edit"], out int id))
                    return id;
                return 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx?returnUrl=AdminAddScheme.aspx");
                return;
            }

            if (!IsPostBack)
            {
                if (EditId > 0)
                {
                    if (litFormTitle != null) litFormTitle.Text = "Edit Scheme";
                    if (btnSaveScheme != null) btnSaveScheme.Text = "Update Scheme";

                    using (SqlConnection con = DataStore.GetConnection())
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand(@"SELECT s.SchemeName, s.Ministry, c.CategoryName, s.MaxIncomeLimit, s.MinAge, s.MaxAge, s.BenefitDescription, s.DetailedDescription
                                                          FROM Schemes s INNER JOIN Categories c ON s.CategoryId = c.CategoryId
                                                          WHERE s.SchemeId = @SchemeId", con);
                        cmd.Parameters.AddWithValue("@SchemeId", EditId);
                        SqlDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            if (txtName != null) txtName.Text = dr["SchemeName"].ToString();
                            if (txtMinistry != null) txtMinistry.Text = dr["Ministry"].ToString();
                            if (txtCategory != null) txtCategory.Text = dr["CategoryName"].ToString();
                            if (txtMaxIncome != null) txtMaxIncome.Text = dr["MaxIncomeLimit"] != DBNull.Value ? Convert.ToDecimal(dr["MaxIncomeLimit"]).ToString("0") : "200000";
                            if (txtMinAge != null) txtMinAge.Text = dr["MinAge"] != DBNull.Value ? dr["MinAge"].ToString() : "18";
                            if (txtMaxAge != null) txtMaxAge.Text = dr["MaxAge"] != DBNull.Value ? dr["MaxAge"].ToString() : "65";
                            if (txtBenefit != null) txtBenefit.Text = dr["BenefitDescription"].ToString();
                            if (txtDescription != null) txtDescription.Text = dr["DetailedDescription"].ToString();
                        }
                        dr.Close();
                    }
                }
            }
        }

        protected void btnSaveScheme_Click(object sender, EventArgs e)
        {
            Page.Validate("SchemeGroup");
            if (!Page.IsValid) return;

            decimal maxIncome = 200000;
            if (txtMaxIncome != null) decimal.TryParse(txtMaxIncome.Text.Trim(), out maxIncome);

            int minAge = 18;
            if (txtMinAge != null) int.TryParse(txtMinAge.Text.Trim(), out minAge);

            int maxAge = 65;
            if (txtMaxAge != null) int.TryParse(txtMaxAge.Text.Trim(), out maxAge);

            string category = txtCategory != null ? txtCategory.Text.Trim() : "Agriculture";
            string cssClass = "badge-agri";
            if (category.ToLower().Contains("housing")) cssClass = "badge-housing";
            else if (category.ToLower().Contains("health")) cssClass = "badge-health";
            else if (category.ToLower().Contains("energy")) cssClass = "badge-energy";
            else if (category.ToLower().Contains("edu")) cssClass = "badge-education";
            else if (category.ToLower().Contains("emp")) cssClass = "badge-employment";

            string name = txtName != null ? txtName.Text.Trim() : "";
            string ministry = txtMinistry != null ? txtMinistry.Text.Trim() : "";
            string benefit = txtBenefit != null ? txtBenefit.Text.Trim() : "";
            string desc = txtDescription != null ? txtDescription.Text.Trim() : "";

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                // Find or create CategoryId
                int categoryId = 1;
                SqlCommand catCmd = new SqlCommand("SELECT CategoryId FROM Categories WHERE CategoryName = @CategoryName", con);
                catCmd.Parameters.AddWithValue("@CategoryName", category);
                object catObj = catCmd.ExecuteScalar();
                if (catObj != null)
                {
                    categoryId = Convert.ToInt32(catObj);
                }
                else
                {
                    SqlCommand insCat = new SqlCommand("INSERT INTO Categories (CategoryName, Description, IconClass, CreatedAt) VALUES (@CategoryName, @Desc, @IconClass, GETDATE()); SELECT SCOPE_IDENTITY();", con);
                    insCat.Parameters.AddWithValue("@CategoryName", category);
                    insCat.Parameters.AddWithValue("@Desc", category + " welfare schemes");
                    insCat.Parameters.AddWithValue("@IconClass", cssClass);
                    categoryId = Convert.ToInt32(insCat.ExecuteScalar());
                }

                if (EditId > 0)
                {
                    SqlCommand cmd = new SqlCommand(@"UPDATE Schemes SET 
                        CategoryId = @CategoryId, SchemeName = @SchemeName, Ministry = @Ministry, 
                        BenefitDescription = @Benefit, DetailedDescription = @Desc, 
                        MaxIncomeLimit = @MaxIncome, MinAge = @MinAge, MaxAge = @MaxAge
                        WHERE SchemeId = @SchemeId", con);
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@SchemeName", name);
                    cmd.Parameters.AddWithValue("@Ministry", ministry);
                    cmd.Parameters.AddWithValue("@Benefit", benefit);
                    cmd.Parameters.AddWithValue("@Desc", desc);
                    cmd.Parameters.AddWithValue("@MaxIncome", maxIncome);
                    cmd.Parameters.AddWithValue("@MinAge", minAge);
                    cmd.Parameters.AddWithValue("@MaxAge", maxAge);
                    cmd.Parameters.AddWithValue("@SchemeId", EditId);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(@"INSERT INTO Schemes 
                        (CategoryId, SchemeName, Ministry, BenefitDescription, DetailedDescription, MaxIncomeLimit, MinAge, MaxAge, EligibleOccupations, EligibleStates, IsActive, CreatedAt)
                        VALUES 
                        (@CategoryId, @SchemeName, @Ministry, @Benefit, @Desc, @MaxIncome, @MinAge, @MaxAge, @Occupations, @States, 1, GETDATE());
                        SELECT SCOPE_IDENTITY();", con);
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@SchemeName", name);
                    cmd.Parameters.AddWithValue("@Ministry", ministry);
                    cmd.Parameters.AddWithValue("@Benefit", benefit);
                    cmd.Parameters.AddWithValue("@Desc", desc);
                    cmd.Parameters.AddWithValue("@MaxIncome", maxIncome);
                    cmd.Parameters.AddWithValue("@MinAge", minAge);
                    cmd.Parameters.AddWithValue("@MaxAge", maxAge);
                    cmd.Parameters.AddWithValue("@Occupations", "All eligible rural citizens");
                    cmd.Parameters.AddWithValue("@States", "All India");
                    int newSchemeId = Convert.ToInt32(cmd.ExecuteScalar());

                    SqlCommand docCmd = new SqlCommand("INSERT INTO SchemeRequiredDocuments (SchemeId, DocumentName, IsMandatory) VALUES (@SchemeId, @DocName, 1)", con);
                    docCmd.Parameters.AddWithValue("@SchemeId", newSchemeId);
                    docCmd.Parameters.AddWithValue("@DocName", "Aadhaar Card");
                    docCmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("AdminSchemes.aspx");
        }
    }
}
