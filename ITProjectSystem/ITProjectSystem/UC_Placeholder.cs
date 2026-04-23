using System.Windows.Forms;
using System.Drawing;

namespace ITProjectSystem
{
    public class UC_Placeholder : UserControl
    {
        public UC_Placeholder(string title)
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;
            Label lbl = new Label
            {
                Text = $"这是【{title}】模块\n功能正在开发中...",
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Font = new Font("微软雅黑", 20, FontStyle.Bold),
                ForeColor = Color.LightGray
            };
            this.Controls.Add(lbl);
        }
    }
}