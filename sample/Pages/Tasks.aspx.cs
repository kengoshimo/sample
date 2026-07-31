using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using sample.Data;

namespace sample.Pages
{
    public partial class Tasks : Page
    {
        private readonly TaskRepository _repo = new TaskRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindGrid();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ddlFilterPriority.SelectedIndex = 0;
            txtFilterFrom.Text = string.Empty;
            txtFilterTo.Text = string.Empty;
            BindGrid();
        }

        protected void gvAllTasks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTask")
            {
                if (Guid.TryParse((string)e.CommandArgument, out var id))
                {
                    _repo.Delete(id);
                    BindGrid();
                    lblMessage.Text = "タスクを削除しました。";
                }
            }
        }

        private void BindGrid()
        {
            string priority = ddlFilterPriority.SelectedValue;
            DateTime? from = null, to = null;
            if (!string.IsNullOrWhiteSpace(txtFilterFrom.Text) && DateTime.TryParse(txtFilterFrom.Text, out var f))
                from = f.Date;
            if (!string.IsNullOrWhiteSpace(txtFilterTo.Text) && DateTime.TryParse(txtFilterTo.Text, out var t))
                to = t.Date;

            gvAllTasks.DataSource = _repo.GetAll(priority, from, to);
            gvAllTasks.DataBind();
        }
    }
}
