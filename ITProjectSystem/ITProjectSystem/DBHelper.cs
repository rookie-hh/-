using System;
using System.Data;
using System.Data.SqlClient;

namespace ITProjectSystem
{
    public static class DBHelper
    {
        // 请修改为你的本地连接字符串
        private static string ConnString = "Server=羽觞;Database=ITProjectDB;Integrated Security=True;TrustServerCertificate=True;";

        public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public static int ExecuteSql(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        // 在 DBHelper.cs 类中添加
        public static void WriteLog(string actionDesc)
        {
            try
            {
                // 自动获取当前登录用户和当前时间
                string sql = "INSERT INTO ActionLogs (Operator, ActionDesc, LogTime) VALUES (@user, @desc, GETDATE())";
                SqlParameter[] ps = {
            new SqlParameter("@user", CurrentUser.UserName), // 确保 CurrentUser.UserName 已赋值
            new SqlParameter("@desc", actionDesc)
        };
                ExecuteSql(sql, ps);
            }
            catch
            {
                // 日志记录失败通常不应阻塞主业务逻辑，这里可以选填错误处理
            }
        }
    }

    // 这里模拟当前登录用户
    public static class CurrentUser
    {
        public static string UserName = ""; // 对应 dbo.Projects.Applicant
        public static string Role = "";
    }
}