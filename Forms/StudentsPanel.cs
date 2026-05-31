using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using RMS.Database;

namespace RMS.Forms
{
    public class StudentsPanel : UserControl
    {
        private DataGridView grid;
        private TextBox txtName, txtRoll, txtClass, txtSection, txtSearch;
        private Button btnSave, btnDelete, btnClear;
        private int selectedId = -1;

        public StudentsPanel()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Student Management",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 82, 118),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            this.Controls.Add(lblTitle);

            // Form Panel
            var formPanel = new Panel
            {
                Size = new Size(860, 130),
                Location = new Point(20, 50),
                BackColor = Color.White
            };
            formPanel.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(200, 200, 200)), 0, 0, formPanel.Width - 1, formPanel.Height - 1);

            AddFormField(formPanel, "Full Name", 10, 15, out txtName);
            AddFormField(formPanel, "Roll No", 230, 15, out txtRoll);
            AddFormField(formPanel, "Class", 450, 15, out txtClass);
            AddFormField(formPanel, "Section", 630, 15, out txtSection);

            btnSave = new Button { Text = "💾 Save", Size = new Size(100, 35), Location = new Point(10, 80), BackColor = Color.FromArgb(26, 82, 118), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnDelete = new Button { Text = "🗑 Delete", Size = new Size(100, 35), Location = new Point(120, 80), BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button { Text = "✖ Clear", Size = new Size(100, 35), Location = new Point(230, 80), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => ClearForm();

            formPanel.Controls.AddRange(new Control[] { btnSave, btnDelete, btnClear });
            this.Controls.Add(formPanel);

            // Search
            txtSearch = new TextBox { Size = new Size(250, 28), Location = new Point(20, 195), Font = new Font("Segoe UI", 10) };
            txtSearch.TextChanged += (s, e) => LoadData(txtSearch.Text);
            this.Controls.Add(txtSearch);

            // Grid
            grid = new DataGridView
            {
                Location = new Point(20, 230),
                Size = new Size(860, 350),
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 242, 250);
            grid.CellClick += Grid_CellClick;
            this.Controls.Add(grid);
        }

        private void AddFormField(Panel p, string label, int x, int y, out TextBox txt)
        {
            var lbl = new Label { Text = label, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true, Location = new Point(x, y) };
            txt = new TextBox { Size = new Size(200, 28), Location = new Point(x, y + 18), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.AddRange(new Control[] { lbl, txt });
        }

        private void LoadData(string search = "")
        {
            string sql = string.IsNullOrEmpty(search)
                ? "SELECT Id, Name, RollNo, Class, Section FROM Students ORDER BY Id DESC"
                : $"SELECT Id, Name, RollNo, Class, Section FROM Students WHERE Name LIKE '%{search}%' OR RollNo LIKE '%{search}%' ORDER BY Id DESC";
            grid.DataSource = DatabaseHelper.ExecuteQuery(sql);
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtRoll.Text = row.Cells["RollNo"].Value.ToString();
            txtClass.Text = row.Cells["Class"].Value.ToString();
            txtSection.Text = row.Cells["Section"].Value?.ToString() ?? "";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtRoll.Text) || string.IsNullOrWhiteSpace(txtClass.Text))
            { MessageBox.Show("Name, Roll No, and Class are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (selectedId == -1)
            {
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Students (Name, RollNo, Class, Section) VALUES (@n,@r,@c,@s)",
                    new SQLiteParameter[] { new SQLiteParameter("@n", txtName.Text), new SQLiteParameter("@r", txtRoll.Text), new SQLiteParameter("@c", txtClass.Text), new SQLiteParameter("@s", txtSection.Text) });
                MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE Students SET Name=@n, RollNo=@r, Class=@c, Section=@s WHERE Id=@id",
                    new SQLiteParameter[] { new SQLiteParameter("@n", txtName.Text), new SQLiteParameter("@r", txtRoll.Text), new SQLiteParameter("@c", txtClass.Text), new SQLiteParameter("@s", txtSection.Text), new SQLiteParameter("@id", selectedId) });
                MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            ClearForm(); LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) { MessageBox.Show("Please select a student to delete.", "Info"); return; }
            if (MessageBox.Show("Delete this student?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Students WHERE Id=@id", new SQLiteParameter[] { new SQLiteParameter("@id", selectedId) });
                ClearForm(); LoadData();
            }
        }

        private void ClearForm()
        {
            selectedId = -1;
            txtName.Text = txtRoll.Text = txtClass.Text = txtSection.Text = "";
        }
    }
}