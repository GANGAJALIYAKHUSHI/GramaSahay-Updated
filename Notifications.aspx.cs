using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gramsahay.Models;

namespace Gramsahay
{
    public partial class Notifications : Page
    {
        protected Literal litUnreadSummary;
        protected Literal litTotalCount;
        protected Literal litUnreadCount;
        protected Literal litReadCount;
        protected Button btnMarkAllRead;
        protected Repeater rptNotifications;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=Notifications.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindNotifications();
            }
        }

        private void BindNotifications()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            var list = new List<NotificationItem>();
            int unreadCount = 0;
            int readCount = 0;

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT NotificationId, Title, IsRead, NotificationType, CreatedAt FROM Notifications WHERE UserId = @UserId ORDER BY CreatedAt DESC", con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    bool isRead = Convert.ToBoolean(dr["IsRead"]);
                    if (isRead) readCount++; else unreadCount++;

                    list.Add(new NotificationItem
                    {
                        Id = Convert.ToInt32(dr["NotificationId"]),
                        Title = dr["Title"].ToString(),
                        IsRead = isRead,
                        Type = dr["NotificationType"].ToString(),
                        TimeAgo = Convert.ToDateTime(dr["CreatedAt"]).ToString("dd MMM yyyy")
                    });
                }
                dr.Close();
            }

            if (rptNotifications != null)
            {
                rptNotifications.DataSource = list;
                rptNotifications.DataBind();
            }

            if (litTotalCount != null) litTotalCount.Text = list.Count.ToString();
            if (litUnreadCount != null) litUnreadCount.Text = unreadCount.ToString();
            if (litReadCount != null) litReadCount.Text = readCount.ToString();
            if (litUnreadSummary != null) litUnreadSummary.Text = $"{unreadCount} unread notifications";
        }

        protected void btnMarkAllRead_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Notifications SET IsRead = 1 WHERE UserId = @UserId", con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.ExecuteNonQuery();
            }
            BindNotifications();
        }

        protected void btnMarkItem_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            int notifId = Convert.ToInt32(btn.CommandArgument);
            int userId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Notifications SET IsRead = 1 WHERE NotificationId = @NotificationId AND UserId = @UserId", con);
                cmd.Parameters.AddWithValue("@NotificationId", notifId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.ExecuteNonQuery();
            }
            BindNotifications();
        }

        protected void btnDismissItem_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            int notifId = Convert.ToInt32(btn.CommandArgument);
            int userId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = DataStore.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Notifications WHERE NotificationId = @NotificationId AND UserId = @UserId", con);
                cmd.Parameters.AddWithValue("@NotificationId", notifId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.ExecuteNonQuery();
            }
            BindNotifications();
        }
    }
}
