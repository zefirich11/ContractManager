using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace ContractManager.Helpers
{
    public static class DatabaseHelper
    {
        private static string connectionString = @"Server=.\SQLEXPRESS;Database=УчетДоговоров;Trusted_Connection=True;";

        public static string ConnectionString => connectionString;

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        public static bool ValidateUser(string username, string password, out string role)
        {
            role = null;
            string hashed = HashPassword(password);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Role FROM Users WHERE Username=@user AND Password=@pass";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", hashed);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        role = result.ToString();
                        return true;
                    }
                }
            }
            return false;
        }

        public static void EnsureDatabase()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Здесь должны быть скрипты создания таблиц, если их нет
                    // Они уже были даны ранее, добавьте при необходимости.
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}\nПроверьте SQL Server.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void WriteLog(string action, string tableName, int recordId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Log (UserName, Action, TableName, RecordId) VALUES (@user, @action, @table, @id)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", UserSession.CurrentUser ?? "system");
                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.Parameters.AddWithValue("@table", tableName);
                        cmd.Parameters.AddWithValue("@id", recordId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        public static void BackupDatabase(string backupPath)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = $"BACKUP DATABASE УчетДоговоров TO DISK = '{backupPath}' WITH INIT";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        public static void RestoreDatabase(string backupPath)
        {
            using (SqlConnection conn = new SqlConnection(@"Server=.\SQLEXPRESS;Trusted_Connection=True;"))
            {
                conn.Open();
                string query = $@"
                    ALTER DATABASE УчетДоговоров SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    RESTORE DATABASE УчетДоговоров FROM DISK = '{backupPath}' WITH REPLACE;
                    ALTER DATABASE УчетДоговоров SET MULTI_USER;";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                    cmd.ExecuteNonQuery();
            }
        }
    }
}