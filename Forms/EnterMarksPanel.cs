using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using RMS.Database;

namespace RMS.Forms
{
    public class EnterMarksPanel : UserControl
    {
        private ComboBox cmbClass, cmbStudent, cmbSubject, cmbExamType, cmbYear;
        private TextBox txtMarks;
        private Button btnSave;
        private DataGridView grid;
        private Label lblTotal, lblPercentage, lblGrade;

        public EnterMarksPanel()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            BuildUI();
            LoadClasses();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "Enter Student Marks", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(26, 82, 118), AutoSize = true, Location = new Point(20, 15) };
            this.Controls.Add(lblTitle);

            var formPanel = new Panel { Size = new Size(860, 200), Location = new Point(20, 50), BackColor = Color.White };
            formPanel.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(200, 200, 200)), 0, 0, formPanel.Width - 1, formPanel.Height - 1);

            // Row 1
            AddLabel(formPanel, "Class", 10, 10);
            cmbClass = AddCombo(formPanel, 10, 30, 150);
            cmbClass.SelectedIndexChanged += CmbClass_Changed;

            AddLabel(formPanel, "Student", 175, 10);
            cmbStudent = AddCombo(formPanel, 175, 30, 200);

            AddLabel(formPanel, "Subject", 390, 10);
            cmbSubject = AddCombo(formPanel, 390, 30, 200);

            // Row 2
            AddLabel(formPanel, "Exam Type", 10, 80);
            cmbExamType = AddCombo(formPanel, 10, 100, 150);
            cmbExamType.Items.AddRange(new object[] { "Annual", "Mid-Term", "Monthly Test", "Pre-Board" });
            cmbExamType.SelectedIndex = 0;

            AddLabel(formPanel, "Year", 175, 80);
            cmbYear = AddCombo(formPanel, 175, 100, 100);
            for (int y = DateTime.Now.Year; y >= DateTime.Now.Year - 5; y--)
                cmbYear.Items.Add(y);
            cmbYear.SelectedIndex = 0;

            AddLabel(formPanel, "Obtained Marks", 290, 80);
            txtMarks = new TextBox { Size = new Size(120, 28), Location = new Point(290, 100), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            txtMarks.TextChanged += TxtMarks_Changed;
            formPanel.Controls.Add(txtMarks);

            // Auto-calc display
            lblTotal = MakeInfoLabel(formPanel, "Total: --", 430, 100);
            lblPercentage = MakeInfoLabel(formPanel, "Percentage: --", 530, 100);
            lblGrade = MakeInfoLabel(formPanel, "Grade: --", 670, 100, true);

            btnSave = new Button { Text = "💾 Save Marks", Size = new Size(150, 40), Location = new Point(10, 148), BackColor = Color.FromArgb(26, 82, 118), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            formPanel.Controls.Add(btnSave);

            this.Controls.Add(formPanel);

            // Results grid
            var lblGrid = new Label { Text = "Existing Results", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(26, 82, 118), AutoSize = true, Location = new Point(20, 265) };
            this.Controls.Add(lblGrid);

            grid = new DataGridView { Location = new Point(20, 292), Size = new Size(860, 280), ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, Font = new Font("Segoe UI", 9), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 242, 250);
            this.Controls.Add(grid);
        }

        private Label MakeInfoLabel(Panel p, string text, int x, int y, bool bold = false)
        {
            var lbl = new Label { Text = text, Font = new Font("Segoe UI", 9, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = bold ? Color.FromArgb(26, 82, 118) : Color.DimGray, AutoSize = true, Location = new Point(x, y + 5) };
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

        private void LoadClasses()
        {
            cmbClass.Items.Clear();
            var dt = DatabaseHelper.ExecuteQuery("SELECT DISTINCT Class FROM Students ORDER BY Class");
            foreach (DataRow row in dt.Rows)
                cmbClass.Items.Add(row["Class"].ToString());
            if (cmbClass.Items.Count > 0) cmbClass.SelectedIndex = 0;
        }

        private void CmbClass_Changed(object sender, EventArgs e)
        {
            if (cmbClass.SelectedItem == null) return;
            string cls = cmbClass.SelectedItem.ToString();

            cmbStudent.Items.Clear();
            var students = DatabaseHelper.ExecuteQuery("SELECT Id, Name, RollNo FROM Students WHERE Class=@c ORDER BY Name", new SQLiteParameter[] { new SQLiteParameter("@c", cls) });
            foreach (DataRow row in students.Rows)
                cmbStudent.Items.Add(new ComboItem(row["Name"] + " (" + row["RollNo"] + ")", Convert.ToInt32(row["Id"])));
            if (cmbStudent.Items.Count > 0) cmbStudent.SelectedIndex = 0;

            cmbSubject.Items.Clear();
            var subjects = DatabaseHelper.ExecuteQuery("SELECT Id, SubjectName, TotalMarks FROM Subjects WHERE Class=@c ORDER BY SubjectName", new SQLiteParameter[] { new SQLiteParameter("@c", cls) });
            foreach (DataRow row in subjects.Rows)
                cmbSubject.Items.Add(new ComboItem(row["SubjectName"].ToString(), Convert.ToInt32(row["Id"]), Convert.ToInt32(row["TotalMarks"])));
            if (cmbSubject.Items.Count > 0) cmbSubject.SelectedIndex = 0;

            LoadGridResults(cls);
        }

        private void TxtMarks_Changed(object sender, EventArgs e)
        {
            if (cmbSubject.SelectedItem == null) return;
            var subItem = cmbSubject.SelectedItem as ComboItem;
            if (subItem == null) return;

            if (double.TryParse(txtMarks.Text, out double obtained))
            {
                int totalMarks = subItem.Extra;
                double pct = totalMarks > 0 ? (obtained / totalMarks) * 100 : 0;
                string grade = Models.GradeCalculator.GetGrade(pct);
                lblTotal.Text = $"Total: {totalMarks}";
                lblPercentage.Text = $"Percentage: {pct:F1}%";
                lblGrade.Text = $"Grade: {grade}";
                lblGrade.ForeColor = grade == "F" ? Color.Red : Color.FromArgb(26, 82, 118);
            }
            else
            {
                lblTotal.Text = "Total: --";
                lblPercentage.Text = "Percentage: --";
                lblGrade.Text = "Grade: --";
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedItem == null || cmbSubject.SelectedItem == null)
            { MessageBox.Show("Please select student and subject.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (!double.TryParse(txtMarks.Text, out double marks))
            { MessageBox.Show("Please enter valid marks.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int studentId = ((ComboItem)cmbStudent.SelectedItem).Id;
            int subjectId = ((ComboItem)cmbSubject.SelectedItem).Id;
            int totalMarks = ((ComboItem)cmbSubject.SelectedItem).Extra;
            string examType = cmbExamType.SelectedItem?.ToString() ?? "Annual";
            int year = Convert.ToInt32(cmbYear.SelectedItem);

            if (marks > totalMarks)
            { MessageBox.Show($"Marks cannot exceed total marks ({totalMarks}).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            // Check if result already exists
            var existing = DatabaseHelper.ExecuteQuery(
                "SELECT Id FROM Results WHERE StudentId=@s AND SubjectId=@sub AND ExamType=@et AND Year=@y",
                new SQLiteParameter[] { new SQLiteParameter("@s", studentId), new SQLiteParameter("@sub", subjectId), new SQLiteParameter("@et", examType), new SQLiteParameter("@y", year) });

            if (existing.Rows.Count > 0)
            {
                int id = Convert.ToInt32(existing.Rows[0]["Id"]);
                DatabaseHelper.ExecuteNonQuery("UPDATE Results SET ObtainedMarks=@m WHERE Id=@id",
                    new SQLiteParameter[] { new SQLiteParameter("@m", marks), new SQLiteParameter("@id", id) });
                MessageBox.Show("Marks updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Results (StudentId, SubjectId, ObtainedMarks, ExamType, Year) VALUES (@s,@sub,@m,@et,@y)",
                    new SQLiteParameter[] { new SQLiteParameter("@s", studentId), new SQLiteParameter("@sub", subjectId), new SQLiteParameter("@m", marks), new SQLiteParameter("@et", examType), new SQLiteParameter("@y", year) });
                MessageBox.Show("Marks saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            txtMarks.Text = "";
            LoadGridResults(cmbClass.SelectedItem?.ToString());
        }

        private void LoadGridResults(string cls)
        {
            if (string.IsNullOrEmpty(cls)) return;
            var dt = DatabaseHelper.ExecuteQuery(@"
                SELECT s.Name AS Student, s.RollNo, sub.SubjectName AS Subject,
                       r.ObtainedMarks AS Obtained, sub.TotalMarks AS Total,
                       ROUND(CAST(r.ObtainedMarks AS REAL)/sub.TotalMarks*100,1) AS Percentage,
                       r.ExamType, r.Year
                FROM Results r
                JOIN Students s ON r.StudentId = s.Id
                JOIN Subjects sub ON r.SubjectId = sub.Id
                WHERE s.Class = @c
                ORDER BY s.Name, sub.SubjectName",
                new SQLiteParameter[] { new SQLiteParameter("@c", cls) });
            grid.DataSource = dt;
        }
    }

    public class ComboItem
    {
        public string Display { get; set; }
        public int Id { get; set; }
        public int Extra { get; set; }
        public ComboItem(string display, int id, int extra = 0) { Display = display; Id = id; Extra = extra; }
        public override string ToString() => Display;
    }
}
