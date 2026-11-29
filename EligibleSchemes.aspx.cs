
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
        protected TextBox txtSearch;
        protected DropDownList ddlCategory;
        protected Repeater rptSchemes;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=EligibleSchemes.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindSchemes();
            }
        }

        private void BindSchemes()
        {
            int userId = Convert.ToInt32(Session["UserId"]);

            string search = txtSearch != null
                ? txtSearch.Text.Trim()
                : "";

            string category = ddlCategory != null
                ? ddlCategory.SelectedValue
                : "All";

            var list = new List<Scheme>();

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                string query = @"
                    SELECT
                        s.SchemeId,
                        s.SchemeName,
                        s.Ministry,
                        c.CategoryName,
                        c.IconClass,
                        s.BenefitDescription,
                        s.DetailedDescription,
                        s.MaxIncomeLimit,
                        s.MinAge,
                        s.MaxAge,
                        CASE
                            WHEN b.BookmarkId IS NOT NULL THEN 1
                            ELSE 0
                        END AS IsSaved,
                        CASE
                            WHEN a.ApplicationId IS NOT NULL THEN 1
                            ELSE 0
                        END AS IsApplied
                    FROM Schemes s
                    INNER JOIN Categories c
                        ON s.CategoryId = c.CategoryId
                    LEFT JOIN UserBookmarks b
                        ON b.SchemeId = s.SchemeId
                        AND b.UserId = @UserId
                    LEFT JOIN Applications a
                        ON a.SchemeId = s.SchemeId
                        AND a.UserId = @UserId
                    WHERE s.IsActive = 1
                    AND (@Category = 'All' OR c.CategoryName = @Category)
                    AND (
                        @Search = ''
                        OR s.SchemeName LIKE @SearchLike
                        OR s.Ministry LIKE @SearchLike
                        OR c.CategoryName LIKE @SearchLike
                    )
                    ORDER BY s.SchemeId ASC";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Category", category);
                cmd.Parameters.AddWithValue("@Search", search);
                cmd.Parameters.AddWithValue("@SearchLike", "%" + search + "%");

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    string iconClass = dr["IconClass"] != DBNull.Value
                        ? dr["IconClass"].ToString()
                        : "badge-agri";

                    if (iconClass == "badge-education")
                        iconClass = "badge-edu";

                    if (iconClass == "badge-employment")
                        iconClass = "badge-emp";

                    string schemeName = dr["SchemeName"].ToString();

                    list.Add(new Scheme
                    {
                        Id = Convert.ToInt32(dr["SchemeId"]),

                        Name = schemeName,

                        Ministry = dr["Ministry"].ToString(),

                        Category = dr["CategoryName"].ToString(),

                        CategoryCssClass = iconClass,

                        Benefit = dr["BenefitDescription"].ToString(),

                        Description = dr["DetailedDescription"].ToString(),

                        MaxIncome = dr["MaxIncomeLimit"] != DBNull.Value
                            ? Convert.ToDecimal(dr["MaxIncomeLimit"])
                            : 0,

                        MinAge = dr["MinAge"] != DBNull.Value
                            ? Convert.ToInt32(dr["MinAge"])
                            : 18,

                        MaxAge = dr["MaxAge"] != DBNull.Value
                            ? Convert.ToInt32(dr["MaxAge"])
                            : 65,

                        IsSaved = Convert.ToInt32(dr["IsSaved"]) == 1,

                        IsApplied = Convert.ToInt32(dr["IsApplied"]) == 1,

                        ApplyUrl = GetOfficialApplyUrl(schemeName)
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

        // Return the official website for each scheme
        public string GetOfficialApplyUrl(string schemeName)
        {
            if (string.IsNullOrEmpty(schemeName))
                return "https://www.myscheme.gov.in/";

            string name = schemeName.ToLower();

            if (name.Contains("kisan"))
                return "https://pmkisan.gov.in/";

            if (name.Contains("awas"))
                return "https://pmayg.nic.in/";

            if (name.Contains("ayushman") || name.Contains("pmjay"))
                return "https://pmjay.gov.in/";

            if (name.Contains("ujjwala"))
                return "https://www.pmuy.gov.in/";

            if (name.Contains("scholarship"))
                return "https://scholarships.gov.in/";

            if (name.Contains("svanidhi"))
                return "https://pmsvanidhi.mohua.gov.in/";

            // General government scheme portal
            return "https://www.myscheme.gov.in/";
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
            LinkButton btn = (LinkButton)sender;

            int schemeId = Convert.ToInt32(btn.CommandArgument);
            int userId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM UserBookmarks WHERE UserId = @UserId AND SchemeId = @SchemeId",
                    con
                );

                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@SchemeId", schemeId);

                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (exists > 0)
                {
                    SqlCommand delCmd = new SqlCommand(
                        "DELETE FROM UserBookmarks WHERE UserId = @UserId AND SchemeId = @SchemeId",
                        con
                    );

                    delCmd.Parameters.AddWithValue("@UserId", userId);
                    delCmd.Parameters.AddWithValue("@SchemeId", schemeId);

                    delCmd.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand insCmd = new SqlCommand(
                        "INSERT INTO UserBookmarks (UserId, SchemeId, SavedAt) VALUES (@UserId, @SchemeId, GETDATE())",
                        con
                    );

                    insCmd.Parameters.AddWithValue("@UserId", userId);
                    insCmd.Parameters.AddWithValue("@SchemeId", schemeId);

                    insCmd.ExecuteNonQuery();
                }
            }

            BindSchemes();
        }
    }
}
