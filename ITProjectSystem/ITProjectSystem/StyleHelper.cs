using System.Drawing;
using System.Windows.Forms;

public static class StyleHelper
{
    public static void ApplyDataGridStyle(DataGridView dgv)
    {
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 234, 237);
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 10, FontStyle.Bold);
        dgv.EnableHeadersVisualStyles = false;
        dgv.GridColor = Color.FromArgb(230, 230, 230);
        dgv.RowTemplate.Height = 40;
    }

    public static void ApplyPrimaryButton(Button btn, Color theme)
    {
        btn.BackColor = theme;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font = new Font("微软雅黑", 10, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
    }
}