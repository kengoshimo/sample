using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using sample.Models;

namespace sample.Data
{
    public class TaskRepository
    {
        private readonly string _serverConnectionString;
        private readonly string _databaseName = "TaskDb";
        private string DatabaseConnectionString => $"{_serverConnectionString};Initial Catalog={_databaseName}";

        public TaskRepository()
        {
            // SqlServer connection string without Initial Catalog (server-level)
            var cs = ConfigurationManager.ConnectionStrings["SqlServer"];
            _serverConnectionString = cs != null ? cs.ConnectionString : "Data Source=(localdb)\\MSSQLLocalDB;Integrated Security=True";
            EnsureDatabaseAndTable();
        }

        private void EnsureDatabaseAndTable()
        {
            using (var conn = new SqlConnection(_serverConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $"IF DB_ID('{_databaseName}') IS NULL CREATE DATABASE [{_databaseName}];";
                    cmd.ExecuteNonQuery();
                }
            }

            // create table if not exists
            using (var conn = new SqlConnection(DatabaseConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"IF OBJECT_ID('dbo.Tasks', 'U') IS NULL
CREATE TABLE dbo.Tasks
(
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    DueDate DATE NULL,
    Priority NVARCHAR(20) NULL
);";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<TaskItem> GetAll(string priority = null, DateTime? from = null, DateTime? to = null)
        {
            var list = new List<TaskItem>();
            using (var conn = new SqlConnection(DatabaseConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    var sql = "SELECT Id, Title, DueDate, Priority FROM dbo.Tasks";
                    var where = new List<string>();
                    if (!string.IsNullOrEmpty(priority) && priority != "All")
                    {
                        where.Add("Priority = @Priority");
                        cmd.Parameters.AddWithValue("@Priority", priority);
                    }
                    if (from.HasValue)
                    {
                        where.Add("DueDate >= @From");
                        cmd.Parameters.AddWithValue("@From", from.Value.Date);
                    }
                    if (to.HasValue)
                    {
                        where.Add("DueDate <= @To");
                        cmd.Parameters.AddWithValue("@To", to.Value.Date);
                    }
                    if (where.Count > 0)
                        sql += " WHERE " + string.Join(" AND ", where);

                    sql += " ORDER BY DueDate ASC";
                    cmd.CommandText = sql;

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new TaskItem
                            {
                                Id = r.GetGuid(0),
                                Title = r.GetString(1),
                                DueDate = r.IsDBNull(2) ? (DateTime?)null : r.GetDateTime(2),
                                Priority = r.IsDBNull(3) ? null : r.GetString(3)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Add(TaskItem item)
        {
            using (var conn = new SqlConnection(DatabaseConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO dbo.Tasks (Id, Title, DueDate, Priority) VALUES (@Id, @Title, @DueDate, @Priority)";
                    cmd.Parameters.AddWithValue("@Id", item.Id);
                    cmd.Parameters.AddWithValue("@Title", item.Title);
                    cmd.Parameters.AddWithValue("@DueDate", (object)item.DueDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Priority", (object)item.Priority ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(Guid id)
        {
            using (var conn = new SqlConnection(DatabaseConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM dbo.Tasks WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
