using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public class UC_ProjectList : UserControl
    {
        DataGridView dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        public UC_ProjectList()
        {
            this.Padding = new Padding(20);
            this.Controls.Add(dgv);
            this.Load += (s, e) => {
                string sql = "SELECT ProjectId, ProjectName, Budget, Status, AdminScore, AdminFeedback FROM Projects WHERE Applicant = @u";
                dgv.DataSource = DBHelper.GetDataTable(sql, new SqlParameter("@u", CurrentUser.UserName));
            };
        }
    }
}