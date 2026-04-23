using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ITProjectSystem
{
    public partial class LoginForm : Form
    {
        private float animationOffset = 0;
        private Timer auroraTimer;
        private TextBox txtUser;
        private TextBox txtPass;
        private CheckBox chkIsAdmin;

        public LoginForm()
        {
            // 1. 窗体基础设置
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;

            // 2. 优化双缓冲
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            InitializeModernUI();

            // 3. 动画计时器
            auroraTimer = new Timer { Interval = 50 };
            auroraTimer.Tick += (s, e) => {
                animationOffset += 0.05f;
                this.Invalidate();
            };
            auroraTimer.Start();
        }

        private void InitializeModernUI()
        {
            // --- 背景容器 (不再使用透明色，改用纯色避免闪烁) ---
            Panel container = new Panel
            {
                Size = new Size(950, 500),
                BackColor = Color.White, // 使用纯色，彻底解决控件消失和闪烁问题
                Location = new Point((this.Width - 950) / 2, (this.Height - 500) / 2)
            };
            this.Controls.Add(container);

            // --- 左侧：品牌区 ---
            Panel leftPanel = new Panel
            {
                Size = new Size(450, 500),
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(20, 30, 60)
            };
            container.Controls.Add(leftPanel);

            Label lblSysName = new Label
            {
                Text = "IT项目决策\n分析系统",
                Font = new Font("微软雅黑", 32, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(40, 80),
                Size = new Size(400, 150),
                BackColor = Color.Transparent
            };
            Label lblSlogan = new Label
            {
                Text = "Data-Driven Analysis Platform\n让数据加速科研，智能辅助决策。",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(160, 160, 180),
                Location = new Point(45, 230),
                Size = new Size(350, 60),
                BackColor = Color.Transparent
            };
            leftPanel.Controls.AddRange(new Control[] { lblSysName, lblSlogan });

            // --- 右侧：登录区 ---
            // 注意：不要给 rightPanel 设置 DockStyle.Fill，有时在某些系统下会引起遮盖
            Panel rightPanel = new Panel
            {
                Size = new Size(500, 500),
                Location = new Point(450, 0), // 手动定位
                BackColor = Color.White
            };
            container.Controls.Add(rightPanel);

            // 标题
            Label lblLoginTitle = new Label
            {
                Text = "账户登录",
                Font = new Font("微软雅黑", 20, FontStyle.Bold),
                Location = new Point(60, 50),
                Size = new Size(200, 40)
            };

            // 账号输入
            Label lb1 = new Label { Text = "账号", Location = new Point(60, 120), ForeColor = Color.Gray, AutoSize = true };
            txtUser = new TextBox
            {
                Location = new Point(60, 145),
                Size = new Size(350, 35),
                Font = new Font("微软雅黑", 12),
                BorderStyle = BorderStyle.FixedSingle
            };

            // 密码输入
            Label lb2 = new Label { Text = "密码", Location = new Point(60, 200), ForeColor = Color.Gray, AutoSize = true };
            txtPass = new TextBox
            {
                Location = new Point(60, 225),
                Size = new Size(350, 35),
                Font = new Font("微软雅黑", 12),
                PasswordChar = '●',
                BorderStyle = BorderStyle.FixedSingle
            };

            chkIsAdmin = new CheckBox
            {
                Text = "管理员模式",
                Location = new Point(60, 280),
                AutoSize = true,
                Font = new Font("微软雅黑", 10)
            };

            // 登录按钮
            Button btnLogin = new Button
            {
                Text = "登 录",
                Location = new Point(60, 330),
                Size = new Size(350, 45),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // 底部链接
            LinkLabel lnkForgot = new LinkLabel { Text = "找回密码", Location = new Point(60, 390), AutoSize = true };
            lnkForgot.Click += (s, e) => new ResetPasswordForm().ShowDialog();

            LinkLabel lnkReg = new LinkLabel { Text = "新用户注册申请", Location = new Point(280, 390), AutoSize = true };
            lnkReg.Click += (s, e) => new RegisterForm().ShowDialog();

            // 核心：按顺序添加并确保显示
            rightPanel.Controls.AddRange(new Control[] { lblLoginTitle, lb1, txtUser, lb2, txtPass, chkIsAdmin, btnLogin, lnkForgot, lnkReg });

            // 强制将内容置顶
            rightPanel.BringToFront();

            // 退出按钮 (放在最外层窗体)
            Button btnExit = new Button
            {
                Text = "✕",
                Size = new Size(30, 30),
                Location = new Point(this.Width - 40, 10),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };
            btnExit.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnExit);
            btnExit.BringToFront();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string sql = "SELECT Role, IsApproved FROM Users WHERE Username=@u AND Password=@p";
            SqlParameter[] ps = {
                new SqlParameter("@u", txtUser.Text.Trim()),
                new SqlParameter("@p", txtPass.Text.Trim())
            };

            try
            {
                using (SqlDataReader reader = SqlHelper.ExecuteReader(sql, ps))
                {
                    // LoginForm.cs 中的登录按钮点击事件内
                    if (reader.Read())
                    {
                        bool isApproved = Convert.ToBoolean(reader["IsApproved"]);
                        string role = reader["Role"].ToString();

                        if (!isApproved)
                        {
                            MessageBox.Show("账号审核中，请联系管理员。");
                            return;
                        }

                        // 记录全局会话
                        UserSession.CurrentUsername = txtUser.Text.Trim();
                        UserSession.CurrentRole = role;

                        if (role == "Admin")
                        {
                            AdminMainForm adminWindow = new AdminMainForm();
                            adminWindow.Show();
                        }
                        else
                        {
                            CurrentUser.UserName = txtUser.Text.Trim();

                            // 2. 查一下他的角色（可选）
                            // CurrentUser.Role = row["Role"].ToString();

                            // 3. 进入主界面
                            UserMainForm main = new UserMainForm();
                            main.Show();
                            this.Hide();
                        }

                        this.Hide(); // 隐藏登录页
                    }
                    // ...
                    else
                    {
                        MessageBox.Show("账号或密码错误");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("数据库错误: " + ex.Message); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // 极光背景渲染
            Graphics g = e.Graphics;
            using (LinearGradientBrush lgb = new LinearGradientBrush(this.ClientRectangle, Color.Black, Color.Black, 45f))
            {
                ColorBlend cb = new ColorBlend();
                cb.Positions = new float[] { 0f, 0.4f, 0.8f, 1f };
                int shift = (int)(25 * Math.Sin(animationOffset));
                cb.Colors = new Color[] {
                    Color.FromArgb(10, 15, 35),
                    Color.FromArgb(20, 50 + shift, 80),
                    Color.FromArgb(40 + shift, 20, 70),
                    Color.FromArgb(10, 15, 35)
                };
                lgb.InterpolationColors = cb;
                g.FillRectangle(lgb, this.ClientRectangle);
            }
        }

        // 允许拖动窗体
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x84) { m.Result = (IntPtr)0x2; return; }
            base.WndProc(ref m);
        }
    }
}