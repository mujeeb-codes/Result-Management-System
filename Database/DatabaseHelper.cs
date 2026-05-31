using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace RMS.Database
{
    public static class DatabaseHelper
    {
        private static string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RMS.db");
        private static string connectionString => $"Data Source={dbPath};Version=3;";

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
                SQLiteConnection.CreateFile(dbPath);

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string[] tables = {
                    @"CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        Role TEXT NOT NULL
                    )",
                    @"CREATE TABLE IF NOT EXISTS Students (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        RollNo TEXT NOT NULL UNIQUE,
                        Class TEXT NOT NULL,
                        Section TEXT
                    )",
                    @"CREATE TABLE IF NOT EXISTS Subjects (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        SubjectName TEXT NOT NULL,
                        Class TEXT NOT NULL,
                        TotalMarks INTEGER NOT NULL DEFAULT 100
                    )",
                    @"CREATE TABLE IF NOT EXISTS Results (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        StudentId INTEGER NOT NULL,
                        SubjectId INTEGER NOT NULL,
                        ObtainedMarks REAL NOT NULL,
                        ExamType TEXT NOT NULL DEFAULT 'Annual',
                        Year INTEGER NOT NULL,
                        FOREIGN KEY(StudentId) REFERENCES Students(Id),
                        FOREIGN KEY(SubjectId) REFERENCES Subjects(Id)
                    )"
                };

                foreach (var sql in tables)
                {
                    using (var cmd = new SQLiteCommand(sql, conn))
                        cmd.ExecuteNonQuery();
                }

                // Seed default users
                SeedData(conn);
            }
        }

        private static void SeedData(SQLiteConnection conn)
        {
            // Admin user
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Users WHERE Username='admin'",
                "INSERT INTO Users (Username, Password, Role) VALUES ('admin', 'admin123', 'Admin')");

            // Teacher user
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Users WHERE Username='teacher'",
                "INSERT INTO Users (Username, Password, Role) VALUES ('teacher', 'teacher123', 'Teacher')");

            // Student user
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Users WHERE Username='student'",
                "INSERT INTO Users (Username, Password, Role) VALUES ('student', 'student123', 'Student')");

            // Sample students
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Students WHERE RollNo='001'",
                "INSERT INTO Students (Name, RollNo, Class, Section) VALUES ('Ahmed Ali', '001', '9', 'A')");
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Students WHERE RollNo='002'",
                "INSERT INTO Students (Name, RollNo, Class, Section) VALUES ('Sara Khan', '002', '9', 'A')");
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Students WHERE RollNo='003'",
                "INSERT INTO Students (Name, RollNo, Class, Section) VALUES ('Usman Tariq', '003', '9', 'B')");

            // Sample subjects
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Subjects WHERE SubjectName='Mathematics' AND Class='9'",
                "INSERT INTO Subjects (SubjectName, Class, TotalMarks) VALUES ('Mathematics', '9', 100)");
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Subjects WHERE SubjectName='English' AND Class='9'",
                "INSERT INTO Subjects (SubjectName, Class, TotalMarks) VALUES ('English', '9', 100)");
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Subjects WHERE SubjectName='Physics' AND Class='9'",
                "INSERT INTO Subjects (SubjectName, Class, TotalMarks) VALUES ('Physics', '9', 100)");
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Subjects WHERE SubjectName='Chemistry' AND Class='9'",
                "INSERT INTO Subjects (SubjectName, Class, TotalMarks) VALUES ('Chemistry', '9', 100)");
            ExecuteIfNotExists(conn,
                "SELECT COUNT(*) FROM Subjects WHERE SubjectName='Urdu' AND Class='9'",
                "INSERT INTO Subjects (SubjectName, Class, TotalMarks) VALUES ('Urdu', '9', 100)");
        }

        private static void ExecuteIfNotExists(SQLiteConnection conn, string checkSql, string insertSql)
        {
            using (var cmd = new SQLiteCommand(checkSql, conn))
            {
                long count = (long)cmd.ExecuteScalar();
                if (count == 0)
                {
                    using (var ins = new SQLiteCommand(insertSql, conn))
                        ins.ExecuteNonQuery();
                }
            }
        }

        public static DataTable ExecuteQuery(string sql, SQLiteParameter[] parameters = null)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    var dt = new DataTable();
                    using (var adapter = new SQLiteDataAdapter(cmd))
                        adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public static int ExecuteNonQuery(string sql, SQLiteParameter[] parameters = null)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string sql, SQLiteParameter[] parameters = null)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
