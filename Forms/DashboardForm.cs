using System;
using System.Drawing;
using System.Windows.Forms;
using RMS.Models;

namespace RMS.Forms
{
    public class DashboardForm : Form
    {
        private Panel panelSidebar;
        private Panel panelContent;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblUser;
        private Panel currentPanel;

        public DashboardForm()
        {
            InitializeComponent();
            LoadDefaultPanel();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1100, 680);
            this.Text = "AL-Hadeed School - Result Management System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1100, 680);
            this.BackColor = Color.FromArgb(245, 246, 250);

            // Header
            panelHeader = new Panel
            {
                Size = new Size(1100, 60),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(26, 82, 118)
            };

            lblTitle = new Label
            {
                Text = "🏫  AL-Hadeed School — Result Management System",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(220, 15)
            };

            lblUser = new Label
            {
                Text = $"👤 {SessionManager.Username}  ({SessionManager.Role})",
                ForeColor = Color.FromArgb(174, 214, 241),
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(900, 20)
            };

            panelHeader.Controls.AddRange(new Control[] { lblTitle, lblUser });

            // Sidebar
            panelSidebar = new Panel
            {
                Size = new Size(200, 620),
                Location = new Point(0, 60),
                BackColor = Color.FromArgb(20, 60, 90)
            };

            BuildSidebar();

            // Content
            panelContent = new Panel
            {
                Size = new Size(900, 620),
                Location = new Point(200, 60),
                BackColor = Color.FromArgb(245, 246, 250)
            };

            this.Controls.AddRange(new Control[] { panelHeader, panelSidebar, panelContent });
        }

        private void BuildSidebar()
        {
            int y = 20;
            string role = SessionManager.Role;

            AddSidebarHeader("MENU", ref y);

            if (role == "Admin" || role == "Teacher")
            {
                AddSidebarButton("🏠  Dashboard", y, ShowHome); y += 45;
                AddSidebarButton("👨‍🎓  Students", y, ShowStudents); y += 45;
                AddSidebarButton("📚  Subjects", y, ShowSubjects); y += 45;
                AddSidebarButton("✏️  Enter Marks", y, ShowEnterMarks); y += 45;
                AddSidebarButton("📊  View Results", y, ShowResults); y += 45;
            }

            if (role == "Student")
            {
                AddSidebarButton("🏠  Dashboard", y, ShowHome); y += 45;
                AddSidebarButton("📊  My Result", y, ShowMyResult); y += 45;
            }

            if (role == "Admin")
            {
                AddSidebarButton("👥  Manage Users", y, ShowUsers); y += 45;
            }

            y += 20;
            AddSidebarButton("🚪  Logout", y, Logout);
        }

        private void AddSidebarHeader(string text, ref int y)
        {
            var lbl = new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(100, 140, 170),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, y)
            };
            panelSidebar.Controls.Add(lbl);
            y += 25;
        }

        private void AddSidebarButton(string text, int y, EventHandler handler)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(200, 40),
                Location = new Point(0, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 100, 140);
            btn.Click += handler;
            panelSidebar.Controls.Add(btn);
        }

        private void LoadPanel(UserControl uc)
        {
            panelContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
        }

        private void LoadDefaultPanel() => ShowHome(null, null);

        private void ShowHome(object s, EventArgs e) => LoadPanel(new HomePanel());
        private void ShowStudents(object s, EventArgs e) => LoadPanel(new StudentsPanel());
        private void ShowSubjects(object s, EventArgs e) => LoadPanel(new SubjectsPanel());
        private void ShowEnterMarks(object s, EventArgs e) => LoadPanel(new EnterMarksPanel());
        private void ShowResults(object s, EventArgs e) => LoadPanel(new ResultsPanel());
        private void ShowMyResult(object s, EventArgs e) => LoadPanel(new MyResultPanel());
        private void ShowUsers(object s, EventArgs e) => LoadPanel(new UsersPanel());

        private void Logout(object s, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Close();
            }
        }
    }
}
