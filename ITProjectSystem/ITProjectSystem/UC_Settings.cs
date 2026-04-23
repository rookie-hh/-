using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ITProjectSystem
{
    public class UC_Settings : UserControl
    {
        private TrackBar trkTech, trkCost, trkRisk;
        private Label lblTech, lblCost, lblRisk, lblTotal;
        private Button btnSave;

        public UC_Settings()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(240, 242, 245); // 浅灰色背景
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // 1. 创建一个居中的白底卡片面板
            Panel card = new Panel
            {
                Size = new Size(500, 550),
                BackColor = Color.White,
                Location = new Point((this.Width - 500) / 2, (this.Height - 550) / 2),
                Anchor = AnchorStyles.None // 自动保持居中
            };
            // 简单的边框效果
            card.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.LightGray, 1), 0, 0, card.Width - 1, card.Height - 1);

            Label title = new Label
            {
                Text = "🎯 决策分析权重配置",
                Font = new Font("微软雅黑", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(0, 30),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // 权重滑块工厂函数
            int startY = 100;
            trkTech = CreateSettingGroup(card, "技术先进性 (Weight_Tech)", ref startY, out lblTech);
            trkRisk = CreateSettingGroup(card, "风险受控度 (Weight_Risk)", ref startY, out lblRisk);
            trkCost = CreateSettingGroup(card, "成本效益比 (Weight_Cost)", ref startY, out lblCost);

            // 总计提示
            lblTotal = new Label
            {
                Text = "当前总计: 100%",
                Font = new Font("微软雅黑", 10, FontStyle.Bold),
                ForeColor = Color.SeaGreen,
                Location = new Point(0, startY + 10),
                Size = new Size(500, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnSave = new Button
            {
                Text = "💾 保存算法配置",
                Size = new Size(300, 45),
                Location = new Point(100, startY + 60),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += SaveSettings;

            card.Controls.AddRange(new Control[] { title, lblTotal, btnSave });
            this.Controls.Add(card);

            // 初始读取数据库值并设置滑块
            LoadCurrentWeights();

            // 绑定滑动事件
            trkTech.Scroll += (s, e) => UpdateUI();
            trkRisk.Scroll += (s, e) => UpdateUI();
            trkCost.Scroll += (s, e) => UpdateUI();
        }

        private TrackBar CreateSettingGroup(Panel parent, string title, ref int y, out Label valLabel)
        {
            Label lbl = new Label { Text = title, Location = new Point(50, y), AutoSize = true, Font = new Font("微软雅黑", 10) };
            TrackBar trk = new TrackBar
            {
                Location = new Point(50, y + 25),
                Width = 320,
                Maximum = 100,
                TickFrequency = 10,
                SmallChange = 1
            };
            valLabel = new Label { Text = "0%", Location = new Point(380, y + 25), AutoSize = true, Font = new Font("Consolas", 12, FontStyle.Bold) };

            parent.Controls.AddRange(new Control[] { lbl, trk, valLabel });
            y += 80;
            return trk;
        }

        private void LoadCurrentWeights()
        {
            // 分别读取数据库
            trkTech.Value = (int)(Convert.ToDouble(SqlHelper.ExecuteScalar("SELECT ConfigValue FROM SystemSettings WHERE ConfigKey='Weight_Tech'")) * 100);
            trkRisk.Value = (int)(Convert.ToDouble(SqlHelper.ExecuteScalar("SELECT ConfigValue FROM SystemSettings WHERE ConfigKey='Weight_Risk'")) * 100);
            // 注意这里带空格，要和你的数据库截图一致
            trkCost.Value = (int)(Convert.ToDouble(SqlHelper.ExecuteScalar("SELECT ConfigValue FROM SystemSettings WHERE ConfigKey='Weight Cost'")) * 100);
            UpdateUI();
        }

        private void UpdateUI()
        {
            lblTech.Text = trkTech.Value + "%";
            lblRisk.Text = trkRisk.Value + "%";
            lblCost.Text = trkCost.Value + "%";

            int total = trkTech.Value + trkRisk.Value + trkCost.Value;
            lblTotal.Text = $"当前总计: {total}%";
            lblTotal.ForeColor = (total == 100) ? Color.SeaGreen : Color.Red;
            btnSave.Enabled = (total == 100); // 只有总和为100才允许保存
        }

        private void SaveSettings(object sender, EventArgs e)
        {
            try
            {
                string sql = "UPDATE SystemSettings SET ConfigValue = @v WHERE ConfigKey = @k";

                // 执行三次更新，对应数据库的三行
                // 解决错误：这里传入两个 SqlParameter，确保 @v 和 @k 都被识别
                SqlHelper.ExecuteNonQuery(sql, new SqlParameter("@v", trkTech.Value / 100.0), new SqlParameter("@k", "Weight_Tech"));
                SqlHelper.ExecuteNonQuery(sql, new SqlParameter("@v", trkRisk.Value / 100.0), new SqlParameter("@k", "Weight_Risk"));
                SqlHelper.ExecuteNonQuery(sql, new SqlParameter("@v", trkCost.Value / 100.0), new SqlParameter("@k", "Weight_Cost"));

                MessageBox.Show("✅ 算法权重已成功同步！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据库保存失败内容：\n" + ex.Message);
            }
        }
    }
}