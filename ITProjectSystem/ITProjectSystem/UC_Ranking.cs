using System.Windows.Forms;
using System.Drawing;
using System.Data;

namespace ITProjectSystem
{
    public class UC_Ranking : UserControl
    {
        public UC_Ranking()
        {
            this.Padding = new Padding(30);
            ListBox lb = new ListBox { Dock = DockStyle.Fill, Font = new Font("微软雅黑", 11) };
            this.Controls.Add(lb);

            DataTable dt = DBHelper.GetDataTable("SELECT TOP 10 ProjectName, AdminScore FROM Projects WHERE Status='已通过' ORDER BY AdminScore DESC");
            foreach (DataRow row in dt.Rows)
            {
                lb.Items.Add($"🏆 分数:{row["AdminScore"]} - {row["ProjectName"]}");
            }
        }
    }
}