using ITProjectSystem;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public class UC_Dashboard : UserControl
    {
        public UC_Dashboard()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(240, 243, 247);
            LoadDashboard();
        }

        public void LoadDashboard()
        {
            this.Controls.Clear();

            // 1. 欢迎语
            Label lblHello = new Label
            {
                Text = $"您好，{CurrentUser.UserName}！欢迎回来",
                Font = new Font("微软雅黑", 16, FontStyle.Bold),
                Location = new Point(30, 25),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            this.Controls.Add(lblHello);

            // 2. 统计卡片容器
            FlowLayoutPanel cardPanel = new FlowLayoutPanel { Location = new Point(30, 80), Size = new Size(1000, 140) };
            this.Controls.Add(cardPanel);

            // 从数据库实时获取数据
            DataTable dtStats = DBHelper.GetDataTable("SELECT Status, COUNT(*) as Num FROM Projects WHERE Applicant = @u GROUP BY Status", new SqlParameter("@u", CurrentUser.UserName));

            // 默认显示三个核心指标
            int total = 0;
            int approved = 0;
            foreach (DataRow r in dtStats.Rows)
            {
                total += Convert.ToInt32(r["Num"]);
                if (r["Status"].ToString() == "已通过") approved = Convert.ToInt32(r["Num"]);
            }

            cardPanel.Controls.Add(CreateStatCard("累计申请项目", total.ToString(), Color.FromArgb(52, 152, 219)));
            cardPanel.Controls.Add(CreateStatCard("已获批立项", approved.ToString(), Color.FromArgb(46, 204, 113)));
            cardPanel.Controls.Add(CreateStatCard("待审核任务", (total - approved).ToString(), Color.FromArgb(241, 194, 5)));

            // 3. 最近活动区域
            Label lblRecent = new Label { Text = "最近申请列表 (Top 5)", Font = new Font("微软雅黑", 11, FontStyle.Bold), Location = new Point(35, 240), AutoSize = true };
            this.Controls.Add(lblRecent);

            DataGridView dgv = new DataGridView
            {
                Location = new Point(30, 270),
                Size = new Size(950, 300),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgv.DataSource = DBHelper.GetDataTable("SELECT TOP 5 ProjectName, Budget, Status, SubmitTime FROM Projects WHERE Applicant = @u ORDER BY SubmitTime DESC", new SqlParameter("@u", CurrentUser.UserName));
            this.Controls.Add(dgv);
        }

        private Panel CreateStatCard(string title, string val, Color theme)
        {
            Panel p = new Panel { Size = new Size(220, 100), BackColor = Color.White, Margin = new Padding(0, 0, 30, 0) };
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(theme, 3), 0, 0, p.Width - 1, p.Height - 1);
            p.Controls.Add(new Label { Text = title, Location = new Point(20, 20), ForeColor = Color.Gray, AutoSize = true });
            p.Controls.Add(new Label { Text = val, Location = new Point(20, 50), Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = theme, AutoSize = true });
            return p;
        }
    }
}