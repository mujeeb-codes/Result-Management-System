using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using RMS.Database;

namespace RMS.Forms
{
    public class SubjectsPanel : UserControl
    {
        private DataGridView grid;
        private TextBox txtSubject, txtClass, txtTotal;
        private Button btnSave, btnDelete, btnClear;
        private int selectedId = -1;

        public SubjectsPanel()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "Subject Management", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(26, 82, 118), AutoSize = true, Location = new Point(20, 15) };
            this.Controls.Add(lblTitle);

            var formPanel = new Panel { Size = new Size(860, 130), Location = new Point(20, 50), BackColor = Color.White };
            formPanel.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(200, 200, 200)), 0, 0, formPanel.Width - 1, formPanel.Height - 1);

            AddField(formPanel, "Subject Name", 10, 15, out txtSubject);
            AddField(formPanel, "Class", 230, 15, out txtClass);
            AddField(formPanel, "Total Marks", 450, 15, out txtTotal);
            txtTotal.Text = "100";

            btnSave = MakeBtn("💾 Save", 10, 80, Color.FromArgb(26, 82, 118)); btnSave.Click += BtnSave_Click;
            btnDelete = MakeBtn("🗑 Delete", 120, 80, Color.FromArgb(192, 57, 43)); btnDelete.Click += BtnDelete_Click;
            btnClear = MakeBtn("✖ Clear", 230, 80, Color.Gray); btnClear.Click += (s, e) => ClearForm();
            formPanel.Controls.AddRange(new Control[] { btnSave, btnDelete, btnClear });
            this.Controls.Add(formPanel);

            grid = new DataGridView { Location = new Point(20, 200), Size = new Size(860, 380), ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, Font = new Font("Segoe UI", 9), SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 242, 250);
            grid.CellClick += Grid_CellClick;
            this.Controls.Add(grid);
        }

        private Button MakeBtn(string text, int x, int y, Color bg)
        {
            var btn = new Button { Text = text, Size = new Size(100, 35), Location = new Point(x, y), BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void AddField(Panel p, string label, int x, int y, out TextBox txt)
        {
            var lbl = new Label { Text = label, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true, Location = new Point(x, y) };
            txt = new TextBox { Size = new Size(200, 28), Location = new Point(x, y + 18), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.AddRange(new Control[] { lbl, txt });
        }

        private void LoadData()
        {
            grid.DataSource = DatabaseHelper.ExecuteQuery("SELECT Id, SubjectName, Class, TotalMarks FROM Subjects ORDER BY Class, SubjectName");
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtSubject.Text = row.Cells["SubjectName"].Value.ToString();
            txtClass.Text = row.Cells["Class"].Value.ToString();
            txtTotal.Text = row.Cells["TotalMarks"].Value.ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubject.Text) || string.IsNullOrWhiteSpace(txtClass.Text))
            { MessageBox.Show("Subject and Class are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int total = int.TryParse(txtTotal.Text, out int t) ? t : 100;
            if (selectedId == -1)
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Subjects (SubjectName, Class, TotalMarks) VALUES (@n,@c,@t)", new SQLiteParameter[] { new SQLiteParameter("@n", txtSubject.Text), new SQLiteParameter("@c", txtClass.Text), new SQLiteParameter("@t", total) });
            else
                DatabaseHelper.ExecuteNonQuery("UPDATE Subjects SET SubjectName=@n, Class=@c, TotalMarks=@t WHERE Id=@id", new SQLiteParameter[] { new SQLiteParameter("@n", txtSubject.Text), new SQLiteParameter("@c", txtClass.Text), new SQLiteParameter("@t", total), new SQLiteParameter("@id", selectedId) });

            MessageBox.Show("Saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm(); LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) { MessageBox.Show("Select a subject first."); return; }
            if (MessageBox.Show("Delete this subject?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { DatabaseHelper.ExecuteNonQuery("DELETE FROM Subjects WHERE Id=@id", new SQLiteParameter[] { new SQLiteParameter("@id", selectedId) }); ClearForm(); LoadData(); }
        }

        private void ClearForm() { selectedId = -1; txtSubject.Text = txtClass.Text = ""; txtTotal.Text = "100"; }
    }
}
