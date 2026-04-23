using System;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public class UC_MppAnalysis : UserControl
    {
        // --- 控件定义 ---
        private Panel topPanel;
        private Panel mainArea;
        private Button btnSelect;
        private Button btnRun;
        private Label lblFilePath;
        private PictureBox picResult;
        private RichTextBox txtReport;
        private Panel pnlLoading;
        private Label lblLoading;

        private string selectedMppPath = "";

        public UC_MppAnalysis()
        {
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // 1. 基础设置
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;
            this.Font = new Font("Microsoft YaHei", 10);

            // 2. 顶部操作栏
            topPanel = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(240, 240, 240), Padding = new Padding(10) };

            btnSelect = new Button
            {
                Text = "📂 选择 MPP 文件",
                Size = new Size(160, 40),
                Location = new Point(20, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White
            };
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.Click += BtnSelect_Click;

            btnRun = new Button
            {
                Text = "⚡ 开始大数据分析",
                Size = new Size(160, 40),
                Location = new Point(190, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Enabled = false
            };
            btnRun.FlatAppearance.BorderSize = 0;
            btnRun.Click += BtnRun_Click;

            lblFilePath = new Label
            {
                Text = "未选择任何项目文件...",
                Location = new Point(370, 30),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            topPanel.Controls.Add(btnSelect);
            topPanel.Controls.Add(btnRun);
            topPanel.Controls.Add(lblFilePath);

            // 3. 中间主显示区 (左右结构)
            mainArea = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f)); // 图表占65%
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f)); // 报告占35%

            picResult = new PictureBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            txtReport = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(45, 52, 54), // 暗色风格报告
                ForeColor = Color.FromArgb(223, 230, 233),
                Font = new Font("Consolas", 11)
            };

            layout.Controls.Add(picResult, 0, 0);
            layout.Controls.Add(txtReport, 1, 0);
            mainArea.Controls.Add(layout);

            // 4. 加载遮罩层 (默认隐藏)
            pnlLoading = new Panel
            {
                Size = new Size(300, 100),
                BackColor = Color.FromArgb(200, 0, 0, 0),
                Visible = false
            };
            lblLoading = new Label
            {
                Text = "🚀 正在调用 Python 内核分析中...\n请稍候",
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            pnlLoading.Controls.Add(lblLoading);

            // 5. 组合控件
            this.Controls.Add(mainArea);
            this.Controls.Add(topPanel);
            this.Controls.Add(pnlLoading); // 置于顶层

            // 居中加载框的简单逻辑
            this.SizeChanged += (s, e) => {
                pnlLoading.Location = new Point((this.Width - pnlLoading.Width) / 2, (this.Height - pnlLoading.Height) / 2);
            };
        }

        // --- 事件逻辑 ---

        private void BtnSelect_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "MS Project文件|*.mpp", Title = "请选择项目进度计划" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedMppPath = ofd.FileName;
                    lblFilePath.Text = Path.GetFileName(selectedMppPath);
                    btnRun.Enabled = true;
                    btnRun.BackColor = Color.FromArgb(39, 174, 96);
                }
            }
        }

        private void BtnRun_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMppPath)) return;

            string scriptPath = Path.Combine(Application.StartupPath, "scripts", "analyze_mpp.py");
            string outputImg = Path.Combine(Application.StartupPath, "temp_result.png");
            string outputTxt = Path.Combine(Application.StartupPath, "temp_report.txt");

            if (!File.Exists(scriptPath))
            {
                MessageBox.Show($"未找到脚本文件：\n{scriptPath}\n请检查 scripts 文件夹！");
                return;
            }

            pnlLoading.Visible = true;
            this.Enabled = false;

            // 开启后台线程执行，防止界面卡死
            System.Threading.Tasks.Task.Run(() => {
                try
                {
                    ProcessStartInfo start = new ProcessStartInfo();
                    start.FileName = "python.exe"; // 确保已加入环境变量
                    start.Arguments = $"\"{scriptPath}\" \"{selectedMppPath}\" \"{outputImg}\" \"{outputTxt}\"";
                    start.UseShellExecute = false;
                    start.CreateNoWindow = true;

                    using (Process process = Process.Start(start))
                    {
                        process.WaitForExit();
                    }

                    // 回到主线程更新 UI
                    this.Invoke(new Action(() => {
                        UpdateDisplay(outputImg, outputTxt);
                        pnlLoading.Visible = false;
                        this.Enabled = true;
                    }));
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() => {
                        MessageBox.Show("内核调用失败: " + ex.Message);
                        pnlLoading.Visible = false;
                        this.Enabled = true;
                    }));
                }
            });
        }

        private void UpdateDisplay(string img, string txt)
        {
            // 刷新图片
            if (File.Exists(img))
            {
                using (FileStream fs = new FileStream(img, FileMode.Open, FileAccess.Read))
                {
                    if (picResult.Image != null) picResult.Image.Dispose();
                    picResult.Image = Image.FromStream(fs);
                }
            }

            // 刷新报告
            if (File.Exists(txt))
            {
                txtReport.Text = File.ReadAllText(txt);
            }
        }
    }
}