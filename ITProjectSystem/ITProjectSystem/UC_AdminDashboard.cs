using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public class UC_AdminDashboard : UserControl
    {
        public UC_AdminDashboard()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(244, 245, 247);
            InitDashboard();
        }

        private void InitDashboard()
        {
            FlowLayoutPanel container = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(30) };

            // 从数据库获取真实数据
            string userPending = GetValue("SELECT COUNT(*) FROM Users WHERE IsApproved = 0");
            string projPending = GetValue("SELECT COUNT(*) FROM Projects WHERE Status = '待审核'");
            string totalBudget = GetValue("SELECT ISNULL(SUM(Budget),0) FROM Projects WHERE Status = '已通过'");
            string avgScore = GetValue("SELECT ISNULL(AVG(AdminScore),0) FROM Projects WHERE Status = '已通过'");

            container.Controls.Add(CreateStatCard("待处理用户", userPending, "👤", Color.FromArgb(52, 152, 219)));
            container.Controls.Add(CreateStatCard("待审项目单", projPending, "📝", Color.FromArgb(155, 89, 182)));
            container.Controls.Add(CreateStatCard("准予立项金额", "￥" + totalBudget, "💰", Color.FromArgb(46, 204, 113)));
            container.Controls.Add(CreateStatCard("立项平均分", avgScore, "⭐", Color.FromArgb(230, 126, 34)));

            this.Controls.Add(container);
        }

        private string GetValue(string sql)
        {
            try
            {
                object res = SqlHelper.ExecuteScalar(sql); // 需在SqlHelper添加ExecuteScalar方法
                return res?.ToString() ?? "0";
            }
            catch { return "Error"; }
        }

        private Panel CreateStatCard(string title, string val, string icon, Color color)
        {
            Panel p = new Panel { Size = new Size(260, 160), BackColor = Color.White, Margin = new Padding(15) };
            // 加个阴影效果或圆边（Winform模拟）
            p.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(color, 5), 0, 0, p.Width, p.Height);

            Label lIcon = new Label { Text = icon, Font = new Font("Segoe UI Emoji", 30), Location = new Point(20, 20), AutoSize = true, ForeColor = color };
            Label lTitle = new Label { Text = title, Font = new Font("微软雅黑", 10), Location = new Point(20, 85), AutoSize = true, ForeColor = Color.Gray };
            Label lVal = new Label { Text = val, Font = new Font("Arial", 18, FontStyle.Bold), Location = new Point(20, 110), AutoSize = true, ForeColor = Color.FromArgb(64, 64, 64) };

            p.Controls.AddRange(new Control[] { lIcon, lTitle, lVal });
            return p;
        }
    }
}