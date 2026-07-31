using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using sample.Data;
using sample.Models;

namespace sample.Pages
{
    public partial class Dashboard : Page
    {
        private readonly TaskRepository _repo = new TaskRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlPageSize.SelectedValue = "10";
                BindGrid();
            }
        }

        protected void BindGrid(string keyword = null)
        {
            var tasks = _repo.GetAll();
            // map to appointment rows
            var rows = tasks.Select((t, idx) => new AppointmentRow
            {
                Id = t.Id,
                ApptDate = t.DueDate?.ToString("yyyy-MM-dd") ?? DateTime.Today.AddDays(idx).ToString("yyyy-MM-dd"),
                ApptTime = "12:00 PM",
                Name = string.IsNullOrEmpty(t.Title) ? "No title" : t.Title,
                Email = (t.Title ?? "user").Replace(" ", "") + "@example.com",
                Phone = "(310) 236-9614",
                Confirmed = t.Priority == "High" ? true : false
            }).ToList();

            if (!string.IsNullOrWhiteSpace(keyword))
                rows = rows.Where(r => r.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || r.Email.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            gvAppointments.DataSource = rows;
            gvAppointments.PageSize = int.Parse(ddlPageSize.SelectedValue);
            gvAppointments.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid(txtSearch.Text?.Trim());
        }

        protected void gvAppointments_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gvAppointments.PageIndex = e.NewPageIndex;
            BindGrid(txtSearch.Text?.Trim());
        }

        protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid(txtSearch.Text?.Trim());
        }

        public class AppointmentRow
        {
            public Guid Id { get; set; }
            public string ApptDate { get; set; }
            public string ApptTime { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public bool Confirmed { get; set; }
        }
    }
}
