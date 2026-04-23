using System;
using System.Drawing;
using System.Runtime;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public partial class AdminMainForm : Form
    {
        private Panel pnlMainContent; // 内容容器

        public AdminMainForm()
        {
            this.Size = new Size(1300, 850);
            this.Text = "IT项目决策分析管理系统 - 后台";
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            // 1. 左侧导航栏
            Panel pnlSidebar = new Panel { Width = 240, Dock = DockStyle.Left, BackColor = Color.FromArgb(43, 45, 49) };

            Label lblLogo = new Label
            {
                Text = "ADMIN PANEL",
                Height = 80,
                Dock = DockStyle.Top,
                ForeColor = Color.White,
                Font = new Font("Arial", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSidebar.Controls.Add(lblLogo);

            string[] menus = { "📊 运行概览", "👤 用户审核", "🔑 验证码分发", "📂 项目终审", "⚙️ 决策算法设置", "📜 系统操作日志", "🚪 退出系统" };
            for (int i = 0; i < menus.Length; i++)
            {
                Button btn = new Button
                {
                    Text = menus[i],
                    Top = 80 + (i * 55),
                    Width = 240,
                    Height = 55,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.LightGray,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(20, 0, 0, 0),
                    Font = new Font("微软雅黑", 10),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += Menu_Click;
                pnlSidebar.Controls.Add(btn);
            }

            // 2. 内容区容器
            pnlMainContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(242, 243, 245) };

            this.Controls.Add(pnlMainContent);
            this.Controls.Add(pnlSidebar);

            // 默认打开概览页
            SwitchModule(new UC_AdminDashboard());
        }

        private void Menu_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            // 重置所有按钮颜色
            foreach (Control c in btn.Parent.Controls)
            {
                if (c is Button)
                {
                    c.BackColor = Color.FromArgb(43, 45, 49);
                    c.ForeColor = Color.LightGray;
                }
            }
            // 高亮当前按钮
            btn.BackColor = Color.FromArgb(0, 120, 215);
            btn.ForeColor = Color.White;

            // 执行切换 (之前的SwitchModule逻辑)
            string menu = btn.Text;
            if (menu.Contains("概览")) SwitchModule(new UC_AdminDashboard());
            else if (menu.Contains("项目终审")) SwitchModule(new UC_ProjectReview());
            else if (menu.Contains("决策算法")) SwitchModule(new UC_Settings());
            else if (menu.Contains("用户审核")) SwitchModule(new UC_UserApproval());
            else if (menu.Contains("验证码")) SwitchModule(new UC_VerifyCode());
            else if (menu.Contains("操作日志")) SwitchModule(new UC_AuditLogs());
            else if (menu.Contains("退出")) Application.Restart();
        }

        private void SwitchModule(UserControl uc)
        {
            pnlMainContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(uc);
        }
    }
}