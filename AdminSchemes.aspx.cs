using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class AdminSchemes : Page
    {
        protected TextBox txtSchemeSearch;
        protected Repeater rptSchemes;
        protected Literal litShowingCount;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx?returnUrl=AdminSchemes.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindSchemes();
            }
        }

        private void BindSchemes()
        {
            if (rptSchemes == null) return;
            string search = txtSchemeSearch != null ? txtSchemeSearch.Text.Trim() : "";
            var list = new List<Scheme>();

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                string query = @"SELECT s.SchemeId, s.SchemeName, s.Ministry, c.CategoryName, c.IconClass, s.MaxIncomeLimit, s.MinAge, s.MaxAge
                                 FROM Schemes s
                                 INNER JOIN Categories c ON s.CategoryId = c.CategoryId
                                 WHERE (@Search = '' OR s.SchemeName LIKE @SearchLike OR s.Ministry LIKE @SearchLike OR c.CategoryName LIKE @SearchLike)
                                 ORDER BY s.SchemeId ASC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Search", search);
                cmd.Parameters.AddWithValue("@SearchLike", "%" + search + "%");

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string iconClass = dr["IconClass"] != DBNull.Value ? dr["IconClass"].ToString() : "badge-agri";
                    if (iconClass == "badge-education") iconClass = "badge-edu";
                    if (iconClass == "badge-employment") iconClass = "badge-emp";

                    list.Add(new Scheme
                    {
                        Id = Convert.ToInt32(dr["SchemeId"]),
                        Name = dr["SchemeName"].ToString(),
                        Ministry = dr["Ministry"].ToString(),
                        Category = dr["CategoryName"].ToString(),
                        CategoryCssClass = iconClass,
                        MaxIncome = dr["MaxIncomeLimit"] != DBNull.Value ? Convert.ToDecimal(dr["MaxIncomeLimit"]) : 0,
                        MinAge = dr["MinAge"] != DBNull.Value ? Convert.ToInt32(dr["MinAge"]) : 18,
                        MaxAge = dr["MaxAge"] != DBNull.Value ? Convert.ToInt32(dr["MaxAge"]) : 65
                    });
                }
                dr.Close();
            }

            rptSchemes.DataSource = list;
            rptSchemes.DataBind();
            if (litShowingCount != null) litShowingCount.Text = list.Count.ToString();
        }

        protected void txtSchemeSearch_TextChanged(object sender, EventArgs e)
        {
            BindSchemes();
        }

        protected void btnDeleteScheme_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            int schemeId = int.Parse(btn.CommandArgument);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();

                SqlCommand delDocs = new SqlCommand("DELETE FROM SchemeRequiredDocuments WHERE SchemeId = @SchemeId", con);
                delDocs.Parameters.AddWithValue("@SchemeId", schemeId);
                delDocs.ExecuteNonQuery();

                SqlCommand delCrit = new SqlCommand("DELETE FROM EligibilityCriteria WHERE SchemeId = @SchemeId", con);
                delCrit.Parameters.AddWithValue("@SchemeId", schemeId);
                delCrit.ExecuteNonQuery();

                SqlCommand delBook = new SqlCommand("DELETE FROM UserBookmarks WHERE SchemeId = @SchemeId", con);
                delBook.Parameters.AddWithValue("@SchemeId", schemeId);
                delBook.ExecuteNonQuery();

                SqlCommand delApps = new SqlCommand("DELETE FROM Applications WHERE SchemeId = @SchemeId", con);
                delApps.Parameters.AddWithValue("@SchemeId", schemeId);
                delApps.ExecuteNonQuery();

                SqlCommand delScheme = new SqlCommand("DELETE FROM Schemes WHERE SchemeId = @SchemeId", con);
                delScheme.Parameters.AddWithValue("@SchemeId", schemeId);
                delScheme.ExecuteNonQuery();
            }

            BindSchemes();
        }
    }
}
