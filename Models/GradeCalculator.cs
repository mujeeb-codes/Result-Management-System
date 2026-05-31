using System;

namespace RMS.Models
{
    public static class GradeCalculator
    {
        public static string GetGrade(double percentage)
        {
            if (percentage >= 90) return "A+";
            if (percentage >= 80) return "A";
            if (percentage >= 70) return "B";
            if (percentage >= 60) return "C";
            if (percentage >= 50) return "D";
            return "F";
        }

        public static string GetRemarks(double percentage)
        {
            if (percentage >= 90) return "Excellent";
            if (percentage >= 80) return "Very Good";
            if (percentage >= 70) return "Good";
            if (percentage >= 60) return "Satisfactory";
            if (percentage >= 50) return "Pass";
            return "Fail";
        }

        public static string GetStatus(double percentage)
        {
            return percentage >= 40 ? "PASS" : "FAIL";
        }
    }

    public class SessionManager
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }
        public static string Role { get; set; }
        public static int StudentId { get; set; } // for student role
    }
}
