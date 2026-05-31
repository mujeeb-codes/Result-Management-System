using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using RMS.Database;
using RMS.Models;

namespace RMS.Forms
{
    public class MyResultPanel : UserControl
    {
        private ComboBox cmbExamType, cmbYear;
        private Button btnView, btnPrint;
        private DataGridView grid;
        private Panel summaryPanel;
        private Label lblName, lblRoll, lblClass;
        private Label lblObtained, lblTotal, lblPct, lblGrade, lblRemarks, lblStatus;

        public MyResultPanel()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            BuildUI();
            LoadStudentInfo();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "My Result", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(26, 82, 118), AutoSize = true, Location = new Point(20, 15) };
            this.Controls.Add(lblTitle);

            // Info card
            var infoCard = new Panel { Size = new Size(860, 80), Location = new Point(20, 50), BackColor = Color.FromArgb(26, 82, 118) };
            lblName = MakeWhiteLabel(infoCard, "Name: --", 20, 15, 14, true);
            lblRoll = MakeWhiteLabel(infoCard, "Roll No: --", 20, 42, 10);
            lblClass = MakeWhiteLabel(infoCard, "Class: --", 250, 42, 10);
            this.Controls.Add(infoCard);

            // Filter
            var filterPanel = new Panel { Size = new Size(860, 65), Location = new Point(20, 145), BackColor = Color.White };
            filterPanel.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(200, 200, 200)), 0, 0, filterPanel.Width - 1, filterPanel.Height - 1);

            filterPanel.Controls.Add(new Label { Text = "Exam Type", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true, Location = new Point(10, 10) });
            cmbExamType = new ComboBox { Size = new Size(150, 28), Location = new Point(10, 28), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbExamType.Items.AddRange(new object[] { "-- All Types --", "Annual", "Mid-Term", "Monthly Test", "Pre-Board" });
            cmbExamType.SelectedIndex = 0;
            filterPanel.Controls.Add(cmbExamType);

            filterPanel.Controls.Add(new Label { Text = "Year", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true, Location = new Point(175, 10) });
            cmbYear = new ComboBox { Size = new Size(100, 28), Location = new Point(175, 28), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbYear.Items.Add("-- All Years --");
            for (int y = DateTime.Now.Year; y >= DateTime.Now.Year - 5; y--) cmbYear.Items.Add(y);
            cmbYear.SelectedIndex = 0;
            filterPanel.Controls.Add(cmbYear);

            btnView = new Button { Text = "📊 View Result", Size = new Size(130, 35), Location = new Point(290, 15), BackColor = Color.FromArgb(26, 82, 118), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnView.FlatAppearance.BorderSize = 0;
            btnView.Click += BtnView_Click;
            filterPanel.Controls.Add(btnView);

            btnPrint = new Button { Text = "🖨 Print", Size = new Size(100, 35), Location = new Point(435, 15), BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;
            filterPanel.Controls.Add(btnPrint);
            this.Controls.Add(filterPanel);

            // Summary
            summaryPanel = new Panel { Size = new Size(860, 65), Location = new Point(20, 225), BackColor = Color.FromArgb(39, 174, 96), Visible = false };
            lblObtained = MakeWhiteLabel(summaryPanel, "Obtained: --", 15, 20, 10);
            lblTotal = MakeWhiteLabel(summaryPanel, "Total: --", 160, 20, 10);
            lblPct = MakeWhiteLabel(summaryPanel, "Percentage: --", 290, 20, 10);
            lblGrade = MakeWhiteLabel(summaryPanel, "Grade: --", 460, 20, 14, true);
            lblRemarks = MakeWhiteLabel(summaryPanel, "", 560, 20, 10);
            lblStatus = MakeWhiteLabel(summaryPanel, "", 700, 20, 13, true);
            this.Controls.Add(summaryPanel);

            // Grid
            grid = new DataGridView { Location = new Point(20, 305), Size = new Size(860, 265), ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, Font = new Font("Segoe UI", 9), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 242, 250);
            this.Controls.Add(grid);
        }

        private Label MakeWhiteLabel(Panel p, string text, int x, int y, int size = 10, bool bold = false)
        {
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = Color.White, AutoSize = true, Location = new Point(x, y) };
            p.Controls.Add(lbl);
            return lbl;
        }

        private void LoadStudentInfo()
        {
            if (SessionManager.StudentId <= 0)
            {
                // Try to find by username
                var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Students WHERE RollNo=@r", new SQLiteParameter[] { new SQLiteParameter("@r", SessionManager.Username) });
                if (dt.Rows.Count > 0)
                {
                    SessionManager.StudentId = Convert.ToInt32(dt.Rows[0]["Id"]);
                    lblName.Text = "Name: " + dt.Rows[0]["Name"].ToString();
                    lblRoll.Text = "Roll No: " + dt.Rows[0]["RollNo"].ToString();
                    lblClass.Text = "Class: " + dt.Rows[0]["Class"].ToString();
                }
                return;
            }
            var sdt = DatabaseHelper.ExecuteQuery("SELECT * FROM Students WHERE Id=@id", new SQLiteParameter[] { new SQLiteParameter("@id", SessionManager.StudentId) });
            if (sdt.Rows.Count > 0)
            {
                lblName.Text = "Name: " + sdt.Rows[0]["Name"].ToString();
                lblRoll.Text = "Roll No: " + sdt.Rows[0]["RollNo"].ToString();
                lblClass.Text = "Class: " + sdt.Rows[0]["Class"].ToString();
            }
        }

        private void BtnView_Click(object sender, EventArgs e)
        {
            if (SessionManager.StudentId <= 0) { MessageBox.Show("Student record not found. Please contact admin.", "Info"); return; }

            var sb = new System.Text.StringBuilder(@"
                SELECT sub.SubjectName AS Subject, r.ObtainedMarks AS Obtained,
                       sub.TotalMarks AS [Total Marks],
                       ROUND(CAST(r.ObtainedMarks AS REAL)/sub.TotalMarks*100,1) AS [Percentage %],
                       r.ExamType AS [Exam Type], r.Year
                FROM Results r
                JOIN Subjects sub ON r.SubjectId = sub.Id
                WHERE r.StudentId = @sid");

            var parms = new System.Collections.Generic.List<SQLiteParameter>();
            parms.Add(new SQLiteParameter("@sid", SessionManager.StudentId));

            string et = cmbExamType.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(et) && !et.StartsWith("--")) { sb.Append(" AND r.ExamType=@et"); parms.Add(new SQLiteParameter("@et", et)); }
            string yr = cmbYear.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(yr) && !yr.StartsWith("--")) { sb.Append(" AND r.Year=@y"); parms.Add(new SQLiteParameter("@y", Convert.ToInt32(yr))); }
            sb.Append(" ORDER BY sub.SubjectName");

            var dt = DatabaseHelper.ExecuteQuery(sb.ToString(), parms.ToArray());
            grid.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                double totalObtained = 0, totalMax = 0;
                foreach (DataRow row in dt.Rows) { totalObtained += Convert.ToDouble(row["Obtained"]); totalMax += Convert.ToDouble(row["Total Marks"]); }
                double pct = totalMax > 0 ? (totalObtained / totalMax) * 100 : 0;
                string grade = GradeCalculator.GetGrade(pct);
                string status = GradeCalculator.GetStatus(pct);

                lblObtained.Text = $"Obtained: {totalObtained}";
                lblTotal.Text = $"Total: {totalMax}";
                lblPct.Text = $"Percentage: {pct:F1}%";
                lblGrade.Text = $"Grade: {grade}";
                lblRemarks.Text = GradeCalculator.GetRemarks(pct);
                lblStatus.Text = status;
                summaryPanel.BackColor = status == "PASS" ? Color.FromArgb(39, 174, 96) : Color.FromArgb(192, 57, 43);
                summaryPanel.Visible = true;
            }
            else
            {
                summaryPanel.Visible = false;
                MessageBox.Show("No results found.", "Info");
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count == 0) { MessageBox.Show("No results to print."); return; }
            var pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                var g = ev.Graphics;
                float y = 40;
                g.DrawString("AL-Hadeed School", new Font("Segoe UI", 18, FontStyle.Bold), Brushes.DarkBlue, 200, y); y += 30;
                g.DrawString("Student Result Card", new Font("Segoe UI", 13, FontStyle.Bold), Brushes.Gray, 260, y); y += 25;
                g.DrawLine(Pens.DarkBlue, 40, y, 760, y); y += 10;
                g.DrawString($"{lblName.Text}   {lblRoll.Text}   {lblClass.Text}", new Font("Segoe UI", 10), Brushes.Black, 40, y); y += 25;
                g.DrawLine(Pens.Gray, 40, y, 760, y); y += 10;

                string[] headers = { "Subject", "Obtained", "Total", "Percentage", "Grade" };
                int[] widths = { 200, 100, 100, 120, 80 };
                int x = 40;
                foreach (var (h, w) in System.Linq.Enumerable.Zip(headers, widths, (h, w) => (h, w)))
                { g.DrawString(h, new Font("Segoe UI", 10, FontStyle.Bold), Brushes.DarkBlue, x, y); x += w; }
                y += 20;

                foreach (DataGridViewRow row in grid.Rows)
                {
                    x = 40;
                    string pct = row.Cells["Percentage %"].Value?.ToString() ?? "0";
                    double pctVal = double.TryParse(pct, out double p) ? p : 0;
                    string[] vals = { row.Cells["Subject"].Value?.ToString(), row.Cells["Obtained"].Value?.ToString(), row.Cells["Total Marks"].Value?.ToString(), pct + "%", GradeCalculator.GetGrade(pctVal) };
                    foreach (var (v, w) in System.Linq.Enumerable.Zip(vals, widths, (v, w) => (v, w)))
                    { g.DrawString(v ?? "", new Font("Segoe UI", 9), Brushes.Black, x, y); x += w; }
                    y += 18;
                }
                y += 15;
                g.DrawLine(Pens.DarkBlue, 40, y, 760, y); y += 10;
                if (summaryPanel.Visible)
                    g.DrawString($"{lblObtained.Text}  {lblTotal.Text}  {lblPct.Text}  {lblGrade.Text}  {lblRemarks.Text}  Result: {lblStatus.Text}", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.DarkBlue, 40, y);
            };
            new PrintPreviewDialog { Document = pd, Width = 900, Height = 700 }.ShowDialog();
        }
    }
}
