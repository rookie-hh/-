using ITProjectSystem;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public class UC_ProjectSubmit : UserControl
    {
        public UC_ProjectSubmit()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);
            InitializeCenteredUI();
        }

        private void InitializeCenteredUI()
        {
            // 背景阴影效果的容器
            Panel mainContainer = new Panel
            {
                Size = new Size(500, 600),
                BackColor = Color.White,
            };
            // 设置位置为父容器中央
            mainContainer.Location = new Point((1100 - 500) / 2, (750 - 600) / 2 - 50);
            this.Controls.Add(mainContainer);

            // 表单标题
            Label title = new Label { Text = "新建项目立项申请", Font = new Font("微软雅黑", 15, FontStyle.Bold), Location = new Point(140, 30), AutoSize = true, ForeColor = Color.DodgerBlue };
            mainContainer.Controls.Add(title);

            // 快捷添加控件
            int startY = 100;
            int spacing = 65;

            var txtName = AddField(mainContainer, "项目名称", startY);
            var numBudget = AddNumericField(mainContainer, "预算金额 (万元)", startY + spacing);
            var txtTech = AddField(mainContainer, "技术栈 (如 Python/C#)", startY + spacing * 2);
            var txtDesc = AddField(mainContainer, "项目简述", startY + spacing * 3, true);

            // 提交按钮
            Button btn = new Button
            {
                Text = "🚀 确认提交申请",
                Size = new Size(340, 45),
                Location = new Point(80, 500),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 11, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => {
                string sql = "INSERT INTO Projects (ProjectName, Applicant, Budget, TechStack, Description, Status, SubmitTime) VALUES (@n,@a,@b,@t,@d,'待审核',GETDATE())";
                DBHelper.ExecuteSql(sql, new SqlParameter("@n", txtName.Text), new SqlParameter("@a", CurrentUser.UserName),
                                         new SqlParameter("@b", numBudget.Value), new SqlParameter("@t", txtTech.Text), new SqlParameter("@d", txtDesc.Text));
                MessageBox.Show("申请已提交成功！请在列表查看进度");
            };
            mainContainer.Controls.Add(btn);
        }

        private TextBox AddField(Panel p, string label, int y, bool multi = false)
        {
            p.Controls.Add(new Label { Text = label, Location = new Point(80, y), AutoSize = true, ForeColor = Color.DimGray });
            TextBox t = new TextBox { Location = new Point(80, y + 20), Width = 340, Font = new Font("微软雅黑", 10) };
            if (multi) { t.Multiline = true; t.Height = 80; }
            p.Controls.Add(t);
            return t;
        }

        private NumericUpDown AddNumericField(Panel p, string label, int y)
        {
            p.Controls.Add(new Label { Text = label, Location = new Point(80, y), AutoSize = true, ForeColor = Color.DimGray });
            NumericUpDown n = new NumericUpDown { Location = new Point(80, y + 20), Width = 340, Maximum = 99999, Font = new Font("微软雅黑", 10) };
            p.Controls.Add(n);
            return n;
        }
    }
}