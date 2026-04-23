using System;
using System.Data;
using System.Data.SqlClient;

namespace ITProjectSystem
{
    public static class SqlHelper
    {
        // 这里替换为你自己的数据库连接字符串
        private static string connString = "Server=羽觞;Database=ITProjectDB;Integrated Security=True;TrustServerCertificate=True;";

        /// <summary>
        /// 执行查询，并返回 DataTable (解决错误1)
        /// </summary>
        /// <param name="sql">SQL语句</param>
        /// <param name="parameters">参数列表(可选)</param>
        public static DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        /// <summary>
        /// 执行非查询操作 (Insert, Update, Delete)
        /// 使用 params 关键字解决错误2：它能同时接受数组或单个参数
        /// </summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// 返回第一行第一列的单个值 (例如 COUNT, SUM)
        /// </summary>
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// 返回 SqlDataReader (用于通过 Load 加载 DataTable 或手动读取)
        /// </summary>
        public static SqlDataReader ExecuteReader(string sql, params SqlParameter[] parameters)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            try
            {
                conn.Open();
                // CommandBehavior.CloseConnection 保证 Reader 关闭时连接也随之关闭
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                conn.Close();
                throw ex;
            }
        }
    }
}