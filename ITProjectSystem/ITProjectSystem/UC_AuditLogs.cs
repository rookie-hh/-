using ITProjectSystem;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public class UC_AuditLogs : UserControl
    {
        private DataGridView dgv;
        private Button btnRefresh;

        public UC_AuditLogs()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;
            InitializeUI();
            LoadLogData(); // 初始加载数据
        }

        private void InitializeUI()
        {
            // 标题
            Label title = new Label
            {
                Text = "📜 系统安全与审计日志 (实时监控)",
                Font = new Font("微软雅黑", 14, FontStyle.Bold),
                Location = new Point(25, 20),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            // 刷新按钮
            btnRefresh = new Button
            {
                Text = "🔄 刷新日志",
                Location = new Point(820, 18),
                Size = new Size(100, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadLogData();

            // 表格容器（带边框效果）
            dgv = new DataGridView
            {
                Location = new Point(25, 70),
                Size = new Size(950, 650),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 249, 250) }
            };

            // 设置表头样式
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersHeight = 35;

            this.Controls.Add(title);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgv);
        }

        public void LoadLogData()
        {
            try
            {
                // 注意：这里确保你的数据库里有 ActionLogs 表，且包含 Operator, ActionDesc, LogTime 字段
                // 如果你的字段名不同（如 UserID），请修改 SQL 语句
                string sql = "SELECT TOP 100 Operator, ActionDesc, LogTime FROM ActionLogs ORDER BY LogTime DESC";

                DataTable dt = DBHelper.GetDataTable(sql);
                dgv.DataSource = dt;

                // 设置中文列名
                if (dgv.Columns.Contains("Operator")) dgv.Columns["Operator"].HeaderText = "操作账号";
                if (dgv.Columns.Contains("ActionDesc")) dgv.Columns["ActionDesc"].HeaderText = "执行动作";
                if (dgv.Columns.Contains("LogTime")) dgv.Columns["LogTime"].HeaderText = "记录时间";
            }
            catch (Exception ex)
            {
                MessageBox.Show("日志加载失败: " + ex.Message);
            }
        }
    }
}