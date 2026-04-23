using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace ITProjectSystem
{
    public class UC_UserApproval : UserControl
    {
        private DataGridView dgvUsers;
        private Button btnApprove, btnReject;

        public UC_UserApproval()
        {
            this.BackColor = Color.White;
            InitializeComponent();
            RefreshData();
        }

        private void InitializeComponent()
        {
            Label lbl = new Label { Text = "👤 待入驻用户审核", Font = new Font("微软雅黑", 14, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };

            dgvUsers = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(850, 450),
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };

            btnApprove = new Button { Text = "批准通过", Location = new Point(20, 520), Size = new Size(120, 40), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnReject = new Button { Text = "拒绝并删除", Location = new Point(160, 520), Size = new Size(120, 40), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnApprove.Click += (s, e) => HandleAction(true);
            btnReject.Click += (s, e) => HandleAction(false);

            this.Controls.AddRange(new Control[] { lbl, dgvUsers, btnApprove, btnReject });
        }

        private void RefreshData()
        {
            DataTable dt = new DataTable();
            using (var reader = SqlHelper.ExecuteReader("SELECT Username, Role, CreatedAt FROM Users WHERE IsApproved = 0", null))
            {
                dt.Load(reader);
            }
            dgvUsers.DataSource = dt;
        }

        private void HandleAction(bool isApprove)
        {
            if (dgvUsers.CurrentRow == null) return;
            string targetUser = dgvUsers.CurrentRow.Cells["Username"].Value.ToString();
            string sql = isApprove ? "UPDATE Users SET IsApproved = 1 WHERE Username = @u" : "DELETE FROM Users WHERE Username = @u";

            SqlHelper.ExecuteNonQuery(sql, new SqlParameter[] { new SqlParameter("@u", targetUser) });
            MessageBox.Show(isApprove ? "该用户已可以正常登录！" : "已移除该申请。");
            RefreshData();
        }
    }
}