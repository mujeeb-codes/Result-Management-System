using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using RMS.Database;
using RMS.Models;

namespace RMS.Forms
{
    public class LoginForm : Form
    {
        private Panel panelLeft;
        private Panel panelRight;
        private Label lblSchoolName;
        private Label lblTagline;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblForgot;
        private PictureBox picLogo;

        public LoginForm()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(900, 550);
            this.Text = "AL-Hadeed School - Result Management System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Left Panel
            panelLeft = new Panel
            {
                Size = new Size(380, 550),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(26, 82, 118)
            };

            lblSchoolName = new Label
            {
                Text = "AL-Hadeed School",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(340, 50),
                Location = new Point(20, 180),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblTagline = new Label
            {
                Text = "Result Management System",
                ForeColor = Color.FromArgb(174, 214, 241),
                Font = new Font("Segoe UI", 12),
                AutoSize = false,
                Size = new Size(340, 30),
                Location = new Point(20, 235),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblDesc = new Label
            {
                Text = "Accurate • Fast • Secure",
                ForeColor = Color.FromArgb(133, 193, 233),
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                AutoSize = false,
                Size = new Size(340, 25),
                Location = new Point(20, 270),
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelLeft.Controls.AddRange(new Control[] { lblSchoolName, lblTagline, lblDesc });

            // Right Panel
            panelRight = new Panel
            {
                Size = new Size(520, 550),
                Location = new Point(380, 0),
                BackColor = Color.White
            };

            lblTitle = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 82, 118),
                AutoSize = true,
                Location = new Point(80, 80)
            };

            Label lblSub = new Label
            {
                Text = "Please login to continue",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(80, 120)
            };

            lblUsername = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                AutoSize = true,
                Location = new Point(80, 175)
            };

            txtUsername = new TextBox
            {
                Size = new Size(360, 35),
                Location = new Point(80, 200),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "admin"
            };

            lblPassword = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                AutoSize = true,
                Location = new Point(80, 255)
            };

            txtPassword = new TextBox
            {
                Size = new Size(360, 35),
                Location = new Point(80, 280),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●',
                Text = "admin123"
            };

            Label lblHint = new Label
            {
                Text = "Logins — Admin: admin/admin123 | Teacher: teacher/teacher123 | Student: student/student123",
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.Gray,
                AutoSize = false,
                Size = new Size(360, 30),
                Location = new Point(80, 320)
            };

            btnLogin = new Button
            {
                Text = "LOGIN",
                Size = new Size(360, 45),
                Location = new Point(80, 360),
                BackColor = Color.FromArgb(26, 82, 118),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            panelRight.Controls.AddRange(new Control[] {
                lblTitle, lblSub, lblUsername, txtUsername,
                lblPassword, txtPassword, lblHint, btnLogin
            });

            this.Controls.AddRange(new Control[] { panelLeft, panelRight });
            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Users WHERE Username=@u AND Password=@p",
                new SQLiteParameter[] {
                    new SQLiteParameter("@u", username),
                    new SQLiteParameter("@p", password)
                });

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                SessionManager.UserId = Convert.ToInt32(row["Id"]);
                SessionManager.Username = row["Username"].ToString();
                SessionManager.Role = row["Role"].ToString();

                // If student, find their student record
                if (SessionManager.Role == "Student")
                {
                    var sdt = DatabaseHelper.ExecuteQuery(
                        "SELECT Id FROM Students WHERE RollNo=@u",
                        new SQLiteParameter[] { new SQLiteParameter("@u", username) });
                    if (sdt.Rows.Count > 0)
                        SessionManager.StudentId = Convert.ToInt32(sdt.Rows[0]["Id"]);
                }

                this.Hide();
                var dashboard = new DashboardForm();
                dashboard.FormClosed += (s, args) => this.Close();
                dashboard.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
