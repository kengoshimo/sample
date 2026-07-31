using System;
using System.Web.UI;
using sample.Data;
using sample.Models;
using sample.Validators;

namespace sample.Pages
{
    public partial class AddTask : Page
    {
        private readonly TaskRepository _repo = new TaskRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            lblError.Text = string.Empty;

            var title = txtTitle.Text?.Trim();
            DateTime? due = null;
            if (!string.IsNullOrEmpty(txtDue.Text))
            {
                if (DateTime.TryParse(txtDue.Text, out var dt))
                    due = dt.Date;
                else
                {
                    lblError.Text = "期限の形式が正しくありません。yyyy-MM-dd の形式で入力してください。";
                    return;
                }
            }

            var item = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = title,
                DueDate = due,
                Priority = ddlPriority.SelectedValue
            };

            var errors = TaskValidator.Validate(item);
            if (errors.Count > 0)
            {
                lblError.Text = string.Join("\n", errors);
                return;
            }

            _repo.Add(item);
            lblMessage.Text = "タスクを追加しました。";
            // redirect to list
            Response.Redirect("~/Pages/Tasks.aspx");
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtTitle.Text = string.Empty;
            txtDue.Text = string.Empty;
            ddlPriority.SelectedIndex = 1;
            lblMessage.Text = string.Empty;
            lblError.Text = string.Empty;
        }
    }
}
