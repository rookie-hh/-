using ITProjectSystem;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public partial class UserMainForm : Form
    {
        private Panel panelSide, panelHeader, panelMain;
        private Label lblTitle;

        public UserMainForm()
        {
            this.Text = "工程项目量化决策系统 - 用户端";
            this.Size = new Size(1200, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            InitUI();
        }

        private void InitUI()
        {
            // 侧边栏
            panelSide = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(44, 62, 80) };
            string[] menus = { "📊 个人工作台", "📝 提交项目申请", "📂 我的项目列表", "📈 智能排名", "🧪 项目大数据分析", "👤 个人信息" };
            for (int i = 0; i < menus.Length; i++)
            {
                Button btn = new Button
                {
                    Text = menus[i],
                    Top = 100 + i * 60,
                    Width = 220,
                    Height = 60,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Font = new Font("微软雅黑", 10),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(20, 0, 0, 0)
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += Menu_Click;
                panelSide.Controls.Add(btn);
            }

            // 头部
            panelHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            lblTitle = new Label { Text = "个人工作台", Font = new Font("微软雅黑", 14, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };
            panelHeader.Controls.Add(lblTitle);

            // 主显示区
            panelMain = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 246, 250) };

            this.Controls.Add(panelMain);
            this.Controls.Add(panelHeader);
            this.Controls.Add(panelSide);

            // 默认加载第一个模块
            SwitchModule(new UC_Dashboard(), "📊 个人工作台");
        }

        private void Menu_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string menuText = btn.Text;
            lblTitle.Text = menuText;

            if (menuText.Contains("工作台")) SwitchModule(new UC_Dashboard(), menuText);
            else if (menuText.Contains("提交")) SwitchModule(new UC_ProjectSubmit(), menuText);
            else if (menuText.Contains("列表")) SwitchModule(new UC_ProjectList(), menuText);
            else if (menuText.Contains("排名")) SwitchModule(new UC_Ranking(), menuText);
            else if (menuText.Contains("分析")) SwitchModule(new UC_MppAnalysis(), menuText);
            else if (menuText.Contains("信息")) SwitchModule(new UC_Profile(), menuText);
        }

        private void SwitchModule(UserControl uc, string title)
        {
            panelMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }
    }
}