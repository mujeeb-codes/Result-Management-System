using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using RMS.Database;
using RMS.Models;

namespace RMS.Forms
{
    public class ResultsPanel : UserControl
    {
        private ComboBox cmbClass, cmbStudent, cmbExamType, cmbYear;
        private Button btnSearch, btnPrint;
        private DataGridView grid;
        private Panel summaryPanel;
        private Label lblTotalObtained, lblTotalMax, lblPercentage, lblGrade, lblRemarks, lblStatus;

        public ResultsPanel()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            BuildUI();
            LoadFilters();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "View Results", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(26, 82, 118), AutoSize = true, Location = new Point(20, 15) };
            this.Controls.Add(lblTitle);

            // Filter Panel
            var filterPanel = new Panel { Size = new Size(860, 80), Location = new Point(20, 50), BackColor = Color.White };
            filterPanel.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(200, 200, 200)), 0, 0, filterPanel.Width - 1, filterPanel.Height - 1);

            AddLabel(filterPanel, "Class", 10, 10); cmbClass = AddCombo(filterPanel, 10, 30, 120); cmbClass.SelectedIndexChanged += LoadStudents;
            AddLabel(filterPanel, "Student", 145, 10); cmbStudent = AddCombo(filterPanel, 145, 30, 200);
            AddLabel(filterPanel, "Exam Type", 360, 10); cmbExamType = AddCombo(filterPanel, 360, 30, 140);
            AddLabel(filterPanel, "Year", 515, 10); cmbYear = AddCombo(filterPanel, 515, 30, 90);

            btnSearch = new Button { Text = "🔍 Search", Size = new Size(110, 35), Location = new Point(620, 25), BackColor = Color.FromArgb(26, 82, 118), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += BtnSearch_Click;

            btnPrint = new Button { Text = "🖨 Print", Size = new Size(100, 35), Location = new Point(745, 25), BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;

            filterPanel.Controls.AddRange(new Control[] { btnSearch, btnPrint });
            this.Controls.Add(filterPanel);

            // Summary Panel
            summaryPanel = new Panel { Size = new Size(860, 70), Location = new Point(20, 145), BackColor = Color.FromArgb(26, 82, 118), Visible = false };
            lblTotalObtained = MakeSummaryLabel(summaryPanel, "Obtained: --", 15);
            lblTotalMax = MakeSummaryLabel(summaryPanel, "Total: --", 160);
            lblPercentage = MakeSummaryLabel(summaryPanel, "Percentage: --", 290);
            lblGrade = MakeSummaryLabel(summaryPanel, "Grade: --", 460, true, 16);
            lblRemarks = MakeSummaryLabel(summaryPanel, "", 560);
            lblStatus = MakeSummaryLabel(summaryPanel, "", 700, true, 14);
            this.Controls.Add(summaryPanel);

            // Grid
            grid = new DataGridView { Location = new Point(20, 225), Size = new Size(860, 340), ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, Font = new Font("Segoe UI", 9), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 242, 250);
            this.Controls.Add(grid);
        }

        private Label MakeSummaryLabel(Panel p, string text, int x, bool bold = false, int size = 10)
        {
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = Color.White, AutoSize = true, Location = new Point(x, 25) };
            p.Controls.Add(lbl);
            return lbl;
        }

        private void AddLabel(Panel p, string text, int x, int y)
        {
            p.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true, Location = new Point(x, y) });
        }

        private ComboBox AddCombo(Panel p, int x, int y, int width)
        {
            var c = new ComboBox { Size = new Size(width, 28), Location = new Point(x, y), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            p.Controls.Add(c);
            return c;
        }

        private void LoadFilters()
        {
            cmbClass.Items.Add("-- All Classes --");
            var dt = DatabaseHelper.ExecuteQuery("SELECT DISTINCT Class FROM Students ORDER BY Class");
            foreach (DataRow row in dt.Rows) cmbClass.Items.Add(row["Class"].ToString());
            cmbClass.SelectedIndex = 0;

            cmbExamType.Items.AddRange(new object[] { "-- All Types --", "Annual", "Mid-Term", "Monthly Test", "Pre-Board" });
            cmbExamType.SelectedIndex = 0;

            cmbYear.Items.Add("-- All Years --");
            for (int y = DateTime.Now.Year; y >= DateTime.Now.Year - 5; y--) cmbYear.Items.Add(y);
            cmbYear.SelectedIndex = 0;
        }

        private void LoadStudents(object sender, EventArgs e)
        {
            cmbStudent.Items.Clear();
            cmbStudent.Items.Add("-- All Students --");
            string cls = cmbClass.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(cls) && !cls.StartsWith("--"))
            {
                var dt = DatabaseHelper.ExecuteQuery("SELECT Id, Name, RollNo FROM Students WHERE Class=@c ORDER BY Name", new SQLiteParameter[] { new SQLiteParameter("@c", cls) });
                foreach (DataRow row in dt.Rows)
                    cmbStudent.Items.Add(new ComboItem(row["Name"] + " (" + row["RollNo"] + ")", Convert.ToInt32(row["Id"])));
            }
            cmbStudent.SelectedIndex = 0;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder(@"
                SELECT s.Name AS Student, s.RollNo, s.Class, sub.SubjectName AS Subject,
                       r.ObtainedMarks AS Obtained, sub.TotalMarks AS [Total Marks],
                       ROUND(CAST(r.ObtainedMarks AS REAL)/sub.TotalMarks*100,1) AS [Percentage %],
                       r.ExamType AS [Exam Type], r.Year
                FROM Results r
                JOIN Students s ON r.StudentId = s.Id
                JOIN Subjects sub ON r.SubjectId = sub.Id
                WHERE 1=1");

            var parms = new System.Collections.Generic.List<SQLiteParameter>();

            string cls = cmbClass.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(cls) && !cls.StartsWith("--"))
            { sb.Append(" AND s.Class=@c"); parms.Add(new SQLiteParameter("@c", cls)); }

            if (cmbStudent.SelectedItem is ComboItem si)
            { sb.Append(" AND r.StudentId=@sid"); parms.Add(new SQLiteParameter("@sid", si.Id)); }

            string et = cmbExamType.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(et) && !et.StartsWith("--"))
            { sb.Append(" AND r.ExamType=@et"); parms.Add(new SQLiteParameter("@et", et)); }

            string yr = cmbYear.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(yr) && !yr.StartsWith("--"))
            { sb.Append(" AND r.Year=@y"); parms.Add(new SQLiteParameter("@y", Convert.ToInt32(yr))); }

            sb.Append(" ORDER BY s.Name, sub.SubjectName");

            var dt = DatabaseHelper.ExecuteQuery(sb.ToString(), parms.ToArray());
            grid.DataSource = dt;

            // Show summary if single student selected
            if (cmbStudent.SelectedItem is ComboItem && dt.Rows.Count > 0)
            {
                double totalObtained = 0, totalMax = 0;
                foreach (DataRow row in dt.Rows)
                {
                    totalObtained += Convert.ToDouble(row["Obtained"]);
                    totalMax += Convert.ToDouble(row["Total Marks"]);
                }
                double pct = totalMax > 0 ? (totalObtained / totalMax) * 100 : 0;
                string grade = GradeCalculator.GetGrade(pct);
                string remarks = GradeCalculator.GetRemarks(pct);
                string status = GradeCalculator.GetStatus(pct);

                lblTotalObtained.Text = $"Obtained: {totalObtained}";
                lblTotalMax.Text = $"Total: {totalMax}";
                lblPercentage.Text = $"Percentage: {pct:F1}%";
                lblGrade.Text = $"Grade: {grade}";
                lblRemarks.Text = remarks;
                lblStatus.Text = status;
                lblStatus.ForeColor = status == "PASS" ? Color.LightGreen : Color.Red;
                summaryPanel.Visible = true;
                grid.Location = new Point(20, 225);
            }
            else
            {
                summaryPanel.Visible = false;
                grid.Location = new Point(20, 145);
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count == 0) { MessageBox.Show("No results to print.", "Info"); return; }

            var pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                var g = ev.Graphics;
                float y = 40;
                string studentName = cmbStudent.SelectedItem is ComboItem ci ? ci.Display : "All Students";

                g.DrawString("AL-Hadeed School", new Font("Segoe UI", 18, FontStyle.Bold), Brushes.DarkBlue, 200, y); y += 30;
                g.DrawString("Result Management System", new Font("Segoe UI", 12), Brushes.Gray, 230, y); y += 25;
                g.DrawLine(Pens.DarkBlue, 40, y, 760, y); y += 15;
                g.DrawString($"Student: {studentName}    Exam: {cmbExamType.SelectedItem}    Year: {cmbYear.SelectedItem}", new Font("Segoe UI", 10), Brushes.Black, 40, y); y += 25;
                g.DrawLine(Pens.Gray, 40, y, 760, y); y += 10;

                // Headers
                string[] headers = { "Subject", "Obtained", "Total", "Percentage", "Grade" };
                int[] widths = { 200, 100, 100, 120, 80 };
                int x = 40;
                foreach (var (h, w) in System.Linq.Enumerable.Zip(headers, widths, (h, w) => (h, w)))
                { g.DrawString(h, new Font("Segoe UI", 10, FontStyle.Bold), Brushes.DarkBlue, x, y); x += w; }
                y += 20;

                foreach (DataGridViewRow row in grid.Rows)
                {
                    x = 40;
                    string subj = row.Cells["Subject"].Value?.ToString() ?? "";
                    string obt = row.Cells["Obtained"].Value?.ToString() ?? "";
                    string tot = row.Cells["Total Marks"].Value?.ToString() ?? "";
                    string pct = row.Cells["Percentage %"].Value?.ToString() ?? "";
                    double pctVal = double.TryParse(pct, out double p) ? p : 0;
                    string grade = GradeCalculator.GetGrade(pctVal);
                    string[] vals = { subj, obt, tot, pct + "%", grade };
                    foreach (var (v, w) in System.Linq.Enumerable.Zip(vals, widths, (v, w) => (v, w)))
                    { g.DrawString(v, new Font("Segoe UI", 9), Brushes.Black, x, y); x += w; }
                    y += 18;
                }

                // Summary
                if (summaryPanel.Visible)
                {
                    y += 15;
                    g.DrawLine(Pens.DarkBlue, 40, y, 760, y); y += 10;
                    g.DrawString($"{lblTotalObtained.Text}   {lblTotalMax.Text}   {lblPercentage.Text}   {lblGrade.Text}   {lblRemarks.Text}   {lblStatus.Text}",
                        new Font("Segoe UI", 10, FontStyle.Bold), Brushes.DarkBlue, 40, y);
                }
            };

            var preview = new PrintPreviewDialog { Document = pd, Width = 900, Height = 700 };
            preview.ShowDialog();
        }
    }
}
