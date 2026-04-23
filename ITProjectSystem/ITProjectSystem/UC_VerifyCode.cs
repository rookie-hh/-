using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace ITProjectSystem
{
    public class UC_VerifyCode : UserControl
    {
        private TextBox txtTargetUser;
        private Label lblCodeDisplay;

        public UC_VerifyCode()
        {
            this.BackColor = Color.White;
            Label lbl = new Label { Text = "🔑 验证码/重置口令分发", Font = new Font("微软雅黑", 14, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };

            Label l1 = new Label { Text = "申请人用户名:", Location = new Point(20, 80), AutoSize = true };
            txtTargetUser = new TextBox { Location = new Point(20, 105), Width = 200, Font = new Font("微软雅黑", 12) };

            Button btnGen = new Button
            {
                Text = "生成并入库",
                Location = new Point(20, 150),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGen.Click += GenerateCode;

            lblCodeDisplay = new Label { Text = "验证码将显示在此", Location = new Point(20, 220), Font = new Font("Consolas", 26, FontStyle.Bold), ForeColor = Color.Crimson, AutoSize = true };

            this.Controls.AddRange(new Control[] { lbl, l1, txtTargetUser, btnGen, lblCodeDisplay });
        }

        private void GenerateCode(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTargetUser.Text)) return;

            string code = new Random().Next(100000, 999999).ToString();
            string sql = "INSERT INTO ResetCodes (Username, Code, ExpireTime) VALUES (@u, @c, @e)";
            SqlParameter[] ps = {
                new SqlParameter("@u", txtTargetUser.Text.Trim()),
                new SqlParameter("@c", code),
                new SqlParameter("@e", DateTime.Now.AddMinutes(15)) // 15分钟有效
            };

            SqlHelper.ExecuteNonQuery(sql, ps);
            lblCodeDisplay.Text = code;
            MessageBox.Show("请将此验证码告知用户，有效期15分钟。");
        }
    }
}