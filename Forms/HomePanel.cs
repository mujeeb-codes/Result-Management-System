using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using RMS.Database;
using RMS.Models;

namespace RMS.Forms
{
    public class HomePanel : UserControl
    {
        public HomePanel()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            BuildUI();
        }

        private void BuildUI()
        {
            // Title
            var lblWelcome = new Label
            {
                Text = $"Welcome, {SessionManager.Username}!",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 82, 118),
                AutoSize = true,
                Location = new Point(30, 30)
            };

            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy"),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(30, 65)
            };

            this.Controls.AddRange(new Control[] { lblWelcome, lblDate });

            if (SessionManager.Role == "Admin" || SessionManager.Role == "Teacher")
            {
                // Stats
                int students = GetCount("SELECT COUNT(*) FROM Students");
                int subjects = GetCount("SELECT COUNT(*) FROM Subjects");
                int results = GetCount("SELECT COUNT(*) FROM Results");

                AddStatCard("👨‍🎓 Total Students", students.ToString(), Color.FromArgb(52, 152, 219), 30, 120);
                AddStatCard("📚 Total Subjects", subjects.ToString(), Color.FromArgb(46, 204, 113), 260, 120);
                AddStatCard("📝 Results Entered", results.ToString(), Color.FromArgb(155, 89, 182), 490, 120);

                // Recent results table
                var lblRecent = new Label
                {
                    Text = "Recent Results",
                    Font = new Font("Segoe UI", 13, FontStyle.Bold),
                    ForeColor = Color.FromArgb(26, 82, 118),
                    AutoSize = true,
                    Location = new Point(30, 280)
                };
                this.Controls.Add(lblRecent);

                var grid = new DataGridView
                {
                    Location = new Point(30, 310),
                    Size = new Size(820, 260),
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    RowHeadersVisible = false,
                    Font = new Font("Segoe UI", 9),
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 82, 118);
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                grid.EnableHeadersVisualStyles = false;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 242, 250);

                var dt = DatabaseHelper.ExecuteQuery(@"
                    SELECT s.Name AS Student, s.RollNo, sub.SubjectName AS Subject,
                           r.ObtainedMarks, sub.TotalMarks, r.ExamType, r.Year
                    FROM Results r
                    JOIN Students s ON r.StudentId = s.Id
                    JOIN Subjects sub ON r.SubjectId = sub.Id
                    ORDER BY r.Id DESC LIMIT 20");
                grid.DataSource = dt;
                this.Controls.Add(grid);
            }
            else
            {
                var lbl = new Label
                {
                    Text = "Use 'My Result' from the sidebar to view your results.",
                    Font = new Font("Segoe UI", 12),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Location = new Point(30, 120)
                };
                this.Controls.Add(lbl);
            }
        }

        private void AddStatCard(string title, string value, Color color, int x, int y)
        {
            var card = new Panel
            {
                Size = new Size(200, 110),
                Location = new Point(x, y),
                BackColor = color
            };

            var lblVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 30, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(220, 240, 255),
                AutoSize = false,
                Size = new Size(185, 30),
                Location = new Point(10, 68)
            };

            card.Controls.AddRange(new Control[] { lblVal, lblTitle });
            this.Controls.Add(card);
        }

        private int GetCount(string sql)
        {
            var result = DatabaseHelper.ExecuteScalar(sql);
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}
