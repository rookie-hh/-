using ITProjectSystem;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem// 确保与你项目的命名空间一致
{
    public class UC_ProjectReview : UserControl
    {
        private DataGridView dgv;
        private TextBox txtName, txtBudget, txtFeedback;
        private NumericUpDown numScore;

        public UC_ProjectReview()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            // 使用 TableLayoutPanel 进行左右布局
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f)); // 左侧列表宽一点
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f)); // 右侧编辑区

            // --- 左侧：项目列表 ---
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(15),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            // 绑定选择事件
            dgv.SelectionChanged += (s, e) => BindSelected();

            // --- 右侧：评审编辑面板 ---
            FlowLayoutPanel pnlEdit = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25),
                BackColor = Color.White,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            // 标题
            pnlEdit.Controls.Add(new Label { Text = "⚖️ 项目量化决策评审", Font = new Font("微软雅黑", 14, FontStyle.Bold), Height = 50, Width = 350, ForeColor = Color.FromArgb(44, 62, 80) });

            // 输入字段
            txtName = CreateInput(pnlEdit, "项目名称 (只读)", true);
            txtBudget = CreateInput(pnlEdit, "申请预算 (万元)", true);

            pnlEdit.Controls.Add(new Label { Text = "综合决策评分 (0-100):", Width = 300, Margin = new Padding(0, 15, 0, 5) });
            numScore = new NumericUpDown { Width = 350, Font = new Font("微软雅黑", 12), Minimum = 0, Maximum = 100, Value = 60 };
            pnlEdit.Controls.Add(numScore);

            txtFeedback = CreateInput(pnlEdit, "评审详细意见 / 反馈", false, 100);

            // 按钮区域
            FlowLayoutPanel btnPnl = new FlowLayoutPanel { Width = 350, Height = 60, Margin = new Padding(0, 20, 0, 0) };

            Button btnOK = new Button { Text = "✅ 批准立项", Width = 160, Height = 45, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 10, FontStyle.Bold) };
            btnOK.Click += (s, e) => SubmitReview("已通过");

            Button btnReject = new Button { Text = "❌ 驳回申请", Width = 160, Height = 45, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 10, FontStyle.Bold) };
            btnReject.Click += (s, e) => SubmitReview("已驳回");

            btnPnl.Controls.Add(btnOK);
            btnPnl.Controls.Add(btnReject);
            pnlEdit.Controls.Add(btnPnl);

            tlp.Controls.Add(dgv, 0, 0);
            tlp.Controls.Add(pnlEdit, 1, 0);
            this.Controls.Add(tlp);

            LoadData(); // 初始加载
        }

        private TextBox CreateInput(Control parent, string label, bool readOnly, int height = 30)
        {
            parent.Controls.Add(new Label { Text = label, Width = 300, Margin = new Padding(0, 15, 0, 5), ForeColor = Color.Gray });
            TextBox t = new TextBox { Width = 350, Height = height, ReadOnly = readOnly, Multiline = height > 30, Font = new Font("微软雅黑", 10) };
            if (readOnly) t.BackColor = Color.FromArgb(245, 245, 245);
            parent.Controls.Add(t);
            return t;
        }

        private void LoadData()
        {
            // 获取待审核的项目
            DataTable dt = DBHelper.GetDataTable("SELECT ProjectId, ProjectName, Applicant, Budget, Status FROM Projects WHERE Status = '待审核' ORDER BY SubmitTime DESC");
            dgv.DataSource = dt;

            // 设置中文列名
            if (dgv.Columns.Count > 0)
            {
                dgv.Columns["ProjectId"].HeaderText = "编号";
                dgv.Columns["ProjectName"].HeaderText = "项目名称";
                dgv.Columns["Applicant"].HeaderText = "申请人";
                dgv.Columns["Budget"].HeaderText = "预算(万)";
                dgv.Columns["Status"].HeaderText = "当前状态";
            }
        }

        private void BindSelected()
        {
            if (dgv.CurrentRow == null || dgv.CurrentRow.Cells["ProjectName"].Value == null) return;

            txtName.Text = dgv.CurrentRow.Cells["ProjectName"].Value.ToString();
            txtBudget.Text = dgv.CurrentRow.Cells["Budget"].Value.ToString();
            txtFeedback.Text = ""; // 切换项目时清空评审意见
        }

        private void SubmitReview(string result)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("请先从左侧列表中选择一个项目。");
                return;
            }

            if (string.IsNullOrEmpty(txtFeedback.Text))
            {
                MessageBox.Show("请输入评审意见。");
                return;
            }

            string id = dgv.CurrentRow.Cells["ProjectId"].Value.ToString();
            string pName = dgv.CurrentRow.Cells["ProjectName"].Value.ToString();

            // 1. 更新项目表
            string sql = "UPDATE Projects SET Status=@s, AdminScore=@score, AdminFeedback=@f WHERE ProjectId=@id";
            SqlParameter[] ps = {
                new SqlParameter("@s", result),
                new SqlParameter("@score", numScore.Value),
                new SqlParameter("@f", txtFeedback.Text),
                new SqlParameter("@id", id)
            };

            int row = DBHelper.ExecuteSql(sql, ps);

            if (row > 0)
            {
                // 2. 写入审计日志 (关键步骤)
                DBHelper.WriteLog($"对项目[{pName}]进行了评审，结果：{result}，评分：{numScore.Value}");

                MessageBox.Show($"项目[{pName}]决策已提交，状态更新为：{result}");
                LoadData(); // 刷新列表
                ClearFields();
            }
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtBudget.Text = "";
            txtFeedback.Text = "";
            numScore.Value = 60;
        }
    }
}