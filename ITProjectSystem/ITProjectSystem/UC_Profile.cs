using ITProjectSystem;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public class UC_Profile : UserControl
    {
        public UC_Profile()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(236, 240, 241);
            LoadProfile();
        }

        public void LoadProfile()
        {
            this.Controls.Clear();
            DataTable dt = DBHelper.GetDataTable("SELECT * FROM Users WHERE Username = @u", new SqlParameter("@u", CurrentUser.UserName));
            if (dt.Rows.Count == 0) return;
            DataRow row = dt.Rows[0];

            // 居中大卡片
            Panel card = new Panel { Size = new Size(700, 450), BackColor = Color.White, Location = new Point((1100 - 700) / 2, 100) };
            this.Controls.Add(card);

            // 左侧装饰栏
            Panel leftStrip = new Panel { Dock = DockStyle.Left, Width = 15, BackColor = Color.FromArgb(44, 62, 80) };
            card.Controls.Add(leftStrip);

            // 信息画板
            PictureBox avatar = new PictureBox { Size = new Size(120, 120), Location = new Point(60, 50), BackColor = Color.LightGray, SizeMode = PictureBoxSizeMode.StretchImage };
            // 这里可以放一个默认头像资源
            card.Controls.Add(avatar);

            Label name = new Label { Text = row["Username"].ToString(), Font = new Font("微软雅黑", 22, FontStyle.Bold), Location = new Point(200, 60), AutoSize = true };
            Label role = new Label { Text = "角色职位: " + row["Role"].ToString(), Font = new Font("微软雅黑", 12), ForeColor = Color.Gray, Location = new Point(205, 110), AutoSize = true };
            card.Controls.Add(name); card.Controls.Add(role);

            // 底部详情区域
            int infoX = 60, infoY = 220;
            AddDetail(card, "🆔 系统唯一标识: " + row["Id"].ToString(), infoX, infoY);
            AddDetail(card, "✅ 账户审核状态: " + (row["IsApproved"].ToString() == "True" ? "已激活" : "未授权"), infoX, infoY + 40);
            AddDetail(card, "🕒 账户注册时间: " + row["CreateTime"].ToString(), infoX, infoY + 80);
            AddDetail(card, "📅 最后操作日期: " + row["CreatedAt"].ToString(), infoX, infoY + 120);

            // 修改密码按钮
            Button btnEdit = new Button { Text = "安全中心 / 修改密码", Location = new Point(500, 370), Width = 160, Height = 35, FlatStyle = FlatStyle.Flat };
            card.Controls.Add(btnEdit);
        }

        private void AddDetail(Panel p, string text, int x, int y)
        {
            p.Controls.Add(new Label { Text = text, Location = new Point(x, y), Font = new Font("微软雅黑", 11), AutoSize = true, ForeColor = Color.FromArgb(44, 62, 80) });
        }
    }
}