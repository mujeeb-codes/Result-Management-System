using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using RMS.Database;

namespace RMS.Forms
{
    public class UsersPanel : UserControl
    {
        private DataGridView grid;
        private TextBox txtUsername, txtPassword;
        private ComboBox cmbRole;
        private Button btnSave, btnDelete, btnClear;
        private int selectedId = -1;

        public UsersPanel()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "User Management", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(26, 82, 118), AutoSize = true, Location = new Point(20, 15) };
            this.Controls.Add(lblTitle);

            var formPanel = new Panel { Size = new Size(860, 130), Location = new Point(20, 50), BackColor = Color.White };
            formPanel.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(200, 200, 200)), 0, 0, formPanel.Width - 1, formPanel.Height - 1);

            AddLabel(formPanel, "Username", 10, 15);
            txtUsername = new TextBox { Size = new Size(200, 28), Location = new Point(10, 33), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            formPanel.Controls.Add(txtUsername);

            AddLabel(formPanel, "Password", 225, 15);
            txtPassword = new TextBox { Size = new Size(200, 28), Location = new Point(225, 33), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            formPanel.Controls.Add(txtPassword);

            AddLabel(formPanel, "Role", 440, 15);
            cmbRole = new ComboBox { Size = new Size(150, 28), Location = new Point(440, 33), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new object[] { "Admin", "Teacher", "Student" });
            cmbRole.SelectedIndex = 1;
            formPanel.Controls.Add(cmbRole);

            var btnS = MakeBtn("💾 Save", 10, 80, Color.FromArgb(26, 82, 118)); btnS.Click += BtnSave_Click; formPanel.Controls.Add(btnS);
            var btnD = MakeBtn("🗑 Delete", 120, 80, Color.FromArgb(192, 57, 43)); btnD.Click += BtnDelete_Click; formPanel.Controls.Add(btnD);
            var btnC = MakeBtn("✖ Clear", 230, 80, Color.Gray); btnC.Click += (s, e) => ClearForm(); formPanel.Controls.Add(btnC);

            this.Controls.Add(formPanel);

            grid = new DataGridView { Location = new Point(20, 200), Size = new Size(860, 380), ReadOnly = true, AllowUserToAddRows = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, Font = new Font("Segoe UI", 9), SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 242, 250);
            grid.CellClick += (s, e) => {
                if (e.RowIndex < 0) return;
                var row = grid.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString();
                cmbRole.SelectedItem = row.Cells["Role"].Value.ToString();
            };
            this.Controls.Add(grid);
        }

        private Button MakeBtn(string text, int x, int y, Color bg)
        {
            var btn = new Button { Text = text, Size = new Size(100, 35), Location = new Point(x, y), BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void AddLabel(Panel p, string text, int x, int y)
        {
            p.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true, Location = new Point(x, y) });
        }

        private void LoadData()
        {
            grid.DataSource = DatabaseHelper.ExecuteQuery("SELECT Id, Username, Password, Role FROM Users ORDER BY Role, Username");
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            { MessageBox.Show("Username and Password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (selectedId == -1)
                DatabaseHelper.ExecuteNonQuery("INSERT INTO Users (Username, Password, Role) VALUES (@u,@p,@r)", new SQLiteParameter[] { new SQLiteParameter("@u", txtUsername.Text), new SQLiteParameter("@p", txtPassword.Text), new SQLiteParameter("@r", cmbRole.SelectedItem.ToString()) });
            else
                DatabaseHelper.ExecuteNonQuery("UPDATE Users SET Username=@u, Password=@p, Role=@r WHERE Id=@id", new SQLiteParameter[] { new SQLiteParameter("@u", txtUsername.Text), new SQLiteParameter("@p", txtPassword.Text), new SQLiteParameter("@r", cmbRole.SelectedItem.ToString()), new SQLiteParameter("@id", selectedId) });

            MessageBox.Show("Saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm(); LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) { MessageBox.Show("Select a user first."); return; }
            if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { DatabaseHelper.ExecuteNonQuery("DELETE FROM Users WHERE Id=@id", new SQLiteParameter[] { new SQLiteParameter("@id", selectedId) }); ClearForm(); LoadData(); }
        }

        private void ClearForm() { selectedId = -1; txtUsername.Text = txtPassword.Text = ""; cmbRole.SelectedIndex = 1; }
    }
}
