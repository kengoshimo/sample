using System;
using System.Collections.Generic;
using sample.Models;

namespace sample.Validators
{
    public static class TaskValidator
    {
        public static IList<string> Validate(TaskItem item)
        {
            var errors = new List<string>();
            if (item == null)
            {
                errors.Add("タスクが正しくありません。");
                return errors;
            }

            if (string.IsNullOrWhiteSpace(item.Title))
                errors.Add("件名を入力してください。");
            else if (item.Title.Length > 200)
                errors.Add("件名は200文字以下で入力してください。");

            if (!string.IsNullOrEmpty(item.Priority))
            {
                var allowed = new[] { "Low", "Normal", "High" };
                if (Array.IndexOf(allowed, item.Priority) < 0)
                    errors.Add("優先度の値が正しくありません。");
            }

            // 期限は任意だが、過去日は警告（アプリ要件に応じて変更可能）
            if (item.DueDate.HasValue && item.DueDate.Value.Date < DateTime.Today)
                errors.Add("期限は過去の日付にできません。");

            return errors;
        }
    }
}
