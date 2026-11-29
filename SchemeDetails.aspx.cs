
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
        protected HyperLink hlApplyOnline;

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
            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT 
                        s.SchemeId,
                        s.SchemeName,
                        s.Ministry,
                        c.CategoryName,
                        s.BenefitDescription,
                        s.DetailedDescription,
                        s.MaxIncomeLimit,
                        s.MinAge,
                        s.MaxAge,
                        s.EligibleOccupations
                    FROM Schemes s
                    INNER JOIN Categories c
                        ON s.CategoryId = c.CategoryId
                    WHERE s.SchemeId = @SchemeId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SchemeId", SchemeId);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string schemeName = dr["SchemeName"].ToString();

                    if (litSchemeName != null)
                        litSchemeName.Text = schemeName;

                    if (litMinistry != null)
                        litMinistry.Text = dr["Ministry"].ToString();

                    if (litDescription != null)
                        litDescription.Text = dr["DetailedDescription"].ToString();

                    if (litBenefit != null)
                        litBenefit.Text = dr["BenefitDescription"].ToString();

                    if (litMinAge != null)
                    {
                        litMinAge.Text =
                            (dr["MinAge"] != DBNull.Value
                            ? dr["MinAge"].ToString()
                            : "18") + " years";
                    }

                    if (litMaxAge != null)
                    {
                        litMaxAge.Text =
                            (dr["MaxAge"] != DBNull.Value
                            ? dr["MaxAge"].ToString()
                            : "65") + " years";
                    }

                    decimal maxInc =
                        dr["MaxIncomeLimit"] != DBNull.Value
                        ? Convert.ToDecimal(dr["MaxIncomeLimit"])
                        : 0;

                    if (litMaxIncome != null)
                        litMaxIncome.Text = "₹" + maxInc.ToString("N0");

                    if (litOccupations != null)
                    {
                        litOccupations.Text =
                            dr["EligibleOccupations"] != DBNull.Value
                            ? dr["EligibleOccupations"].ToString()
                            : "All";
                    }

                    if (badgeCategory != null)
                        badgeCategory.InnerText = dr["CategoryName"].ToString();

                    // Set official government portal link
                    if (hlApplyOnline != null)
                    {
                        hlApplyOnline.NavigateUrl =
                            GetOfficialApplyUrl(schemeName);
                    }
                }

                dr.Close();
            }
        }

        private string GetOfficialApplyUrl(string schemeName)
        {
            if (string.IsNullOrWhiteSpace(schemeName))
                return "https://www.myscheme.gov.in/";

            string name = schemeName.ToLower().Trim();

            if (name.Contains("pm kisan") ||
                name.Contains("kisan samman"))
            {
                return "https://pmkisan.gov.in/";
            }

            if (name.Contains("awas") ||
                name.Contains("housing"))
            {
                return "https://pmayg.nic.in/";
            }

            if (name.Contains("ayushman") ||
                name.Contains("pmjay"))
            {
                return "https://pmjay.gov.in/";
            }

            if (name.Contains("ujjwala"))
            {
                return "https://www.pmuy.gov.in/";
            }

            if (name.Contains("scholarship"))
            {
                return "https://scholarships.gov.in/";
            }

            if (name.Contains("svanidhi"))
            {
                return "https://pmsvanidhi.mohua.gov.in/";
            }

            return "https://www.myscheme.gov.in/";
        }
    }
}
