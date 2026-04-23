using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient; // 如果使用 .NET Core, 请改为 Microsoft.Data.SqlClient

namespace ITProjectSystem
{
    public partial class RegisterForm : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private TextBox txtSecret;
        private ComboBox cmbRole;
        private Label lblSecretHint;

        public RegisterForm()
        {
            // 窗体基础设置
            this.Size = new Size(500, 680);
            this.Text = "账户注册";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            InitializeUI();
        }

        private void InitializeUI()
        {
            // 标题
            Label lblTitle = new Label
            {
                Text = "申请新账户",
                Font = new Font("微软雅黑", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                Location = new Point(50, 40),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // 1. 用户名
            Label lb1 = new Label { Text = "用户名 / Username", Location = new Point(50, 110), AutoSize = true, ForeColor = Color.DimGray };
            txtUser = new TextBox { Location = new Point(50, 135), Size = new Size(380, 35), Font = new Font("微软雅黑", 12) };

            // 2. 密码
            Label lb2 = new Label { Text = "设置密码 / Password", Location = new Point(50, 195), AutoSize = true, ForeColor = Color.DimGray };
            txtPass = new TextBox { Location = new Point(50, 220), Size = new Size(380, 35), Font = new Font("微软雅黑", 12), PasswordChar = '●' };

            // 3. 角色选择
            Label lb3 = new Label { Text = "账户类型 / Account Type", Location = new Point(50, 280), AutoSize = true, ForeColor = Color.DimGray };
            cmbRole = new ComboBox
            {
                Location = new Point(50, 305),
                Size = new Size(380, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("微软雅黑", 12)
            };
            cmbRole.Items.AddRange(new string[] { "普通用户 (需审核)", "管理员 (需密钥)" });
            cmbRole.SelectedIndex = 0;
            cmbRole.SelectedIndexChanged += CmbRole_SelectedIndexChanged;

            // 4. 管理员密钥 (初始隐藏)
            lblSecretHint = new Label { Text = "管理员注册密钥 / Admin Secret Key", Location = new Point(50, 365), AutoSize = true, ForeColor = Color.IndianRed, Visible = false };
            txtSecret = new TextBox
            {
                Location = new Point(50, 390),
                Size = new Size(380, 35),
                Font = new Font("微软雅黑", 12),
                Visible = false,
                PasswordChar = '*'
            };

            // 5. 注册按钮
            Button btnReg = new Button
            {
                Text = "立即提交申请",
                Location = new Point(50, 480),
                Size = new Size(380, 50),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnReg.FlatAppearance.BorderSize = 0;
            btnReg.Click += BtnReg_Click;

            // 6. 返回登录
            LinkLabel lnkBack = new LinkLabel { Text = "返回登录界面", Location = new Point(200, 550), AutoSize = true };
            lnkBack.Click += (s, e) => this.Close();

            // 添加到控件集合
            this.Controls.AddRange(new Control[] { lb1, txtUser, lb2, txtPass, lb3, cmbRole, lblSecretHint, txtSecret, btnReg, lnkBack });
        }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 如果选择管理员，显示密钥输入框
            bool isAdmin = cmbRole.SelectedIndex == 1;
            lblSecretHint.Visible = isAdmin;
            txtSecret.Visible = isAdmin;
        }

        private void BtnReg_Click(object sender, EventArgs e)
        {
            // 基础校验
            if (string.IsNullOrEmpty(txtUser.Text.Trim()) || string.IsNullOrEmpty(txtPass.Text.Trim()))
            {
                MessageBox.Show("用户名和密码不能为空！");
                return;
            }

            string role = cmbRole.SelectedIndex == 1 ? "Admin" : "User";
            bool approved = false;

            // 管理员密钥逻辑
            if (role == "Admin")
            {
                if (txtSecret.Text != "ADMIN888") // 这里的密钥你可以自己改
                {
                    MessageBox.Show("管理员密钥验证失败！无法注册管理账号。");
                    return;
                }
                approved = true; // 管理员密钥正确，直接设为已审核
            }

            // 执行数据库插入
            string sql = "INSERT INTO Users (Username, Password, Role, IsApproved) VALUES (@u, @p, @r, @a)";

            // 构造 SqlParameters 数组 (修正了之前零散传参的错误)
            SqlParameter[] ps = {
                new SqlParameter("@u", txtUser.Text.Trim()),
                new SqlParameter("@p", txtPass.Text.Trim()),
                new SqlParameter("@r", role),
                new SqlParameter("@a", approved)
            };

            try
            {
                int result = SqlHelper.ExecuteNonQuery(sql, ps);
                if (result > 0)
                {
                    if (role == "Admin")
                        MessageBox.Show("管理员账户注册成功，请直接登录！", "成功");
                    else
                        MessageBox.Show("申请已提交！请等待管理员审核通过后再登录。", "已提交");

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                // 如果 Username 有唯一约束，这里会捕获冲突异常
                if (ex.Message.Contains("Unique") || ex.Message.Contains("PRIMARY"))
                    MessageBox.Show("该用户名已存在，请尝试其他名称。");
                else
                    MessageBox.Show("注册失败：" + ex.Message);
            }
        }
    }
}