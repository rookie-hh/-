
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public class ResetPasswordForm : Form
    {
        private TextBox txtUser, txtCode, txtNewPass;

        public ResetPasswordForm()
        {
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "密码找回与重置";
            InitializeUI();
        }

        private void InitializeUI()
        {
            Label lbl = new Label
            {
                Text = "找回密码流程：\n1. 输入账号提交申请\n2. 从管理员处获取验证码\n3. 输入新密码重置",
                Location = new Point(50, 20),
                Size = new Size(350, 80),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lbl);

            AddField("您的账号", 110, out txtUser);
            Button btnReq = new Button { Text = "提交修改申请", Location = new Point(310, 130), Size = new Size(90, 30) };
            btnReq.Click += (s, e) => MessageBox.Show("申请已记录！请联系管理员获取【验证码】。");
            this.Controls.Add(btnReq);

            AddField("输入验证码", 190, out txtCode);
            AddField("新密码", 270, out txtNewPass, true);

            Button btnSubmit = new Button
            {
                Text = "确认修改密码",
                Location = new Point(50, 360),
                Size = new Size(350, 45),
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSubmit.Click += BtnSubmit_Click;
            this.Controls.Add(btnSubmit);
        }

        private void AddField(string lab, int y, out TextBox tb, bool isPass = false)
        {
            this.Controls.Add(new Label { Text = lab, Location = new Point(50, y), AutoSize = true });
            tb = new TextBox { Location = new Point(50, y + 25), Size = new Size(350, 30), PasswordChar = isPass ? '●' : '\0' };
            this.Controls.Add(tb);
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            // 修正点：将单个参数包装进数组 new SqlParameter[] { ... }
            string sql = "SELECT VerificationCode FROM Users WHERE Username=@u";
            SqlParameter[] ps1 = { new SqlParameter("@u", txtUser.Text.Trim()) };

            object code = SqlHelper.ExecuteScalar(sql, ps1);

            if (code != null && code != DBNull.Value && code.ToString() == txtCode.Text.Trim() && !string.IsNullOrEmpty(txtCode.Text))
            {
                string upSql = "UPDATE Users SET Password=@p, VerificationCode=NULL WHERE Username=@u";
                SqlParameter[] ps2 = {
            new SqlParameter("@p", txtNewPass.Text.Trim()),
            new SqlParameter("@u", txtUser.Text.Trim())
        };
                SqlHelper.ExecuteNonQuery(upSql, ps2);
                MessageBox.Show("重置成功，请使用新密码登录！");
                this.Close();
            }
            else
            {
                MessageBox.Show("验证码无效、已过期或账号不存在！");
            }
        }
    }
}