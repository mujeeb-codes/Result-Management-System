# 🏫 Result Management System — AL-Hadeed School

A desktop application built with **C# and .NET Framework** to automate the school result management process. Replaces manual paper-based result handling with a fast, secure, and role-based digital system.

---

## 🖥️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Language | C# |
| Framework | .NET Framework 4.8 |
| UI | Windows Forms |
| Database | SQLite (local, auto-created) |
| IDE | Visual Studio |

---

## 👥 Role-Based Access

### 🔴 Admin
- Full control over the system
- Manage students, subjects, and user accounts
- View and enter results for all classes

### 🟡 Teacher
- Add and manage student records
- Enter marks for any student and class
- View and print results

### 🟢 Student
- Login with Roll Number
- View personal result card
- Print result instantly

---

## ✅ Features

- Secure role-based login system
- Auto-calculates **Total**, **Percentage**, and **Grade** (A+ to F)
- Instant **PASS / FAIL** status
- Filter results by class, exam type, and year
- Print-ready result cards
- Lightweight SQLite database (auto-created on first run)
- Sample data pre-loaded on first launch

---

## 📊 Grade System

| Percentage | Grade | Remarks |
|-----------|-------|---------|
| 90% and above | A+ | Excellent |
| 80% - 89% | A | Very Good |
| 70% - 79% | B | Good |
| 60% - 69% | C | Satisfactory |
| 50% - 59% | D | Pass |
| Below 50% | F | Fail |

---

## 🗄️ Database Design

| Table | Purpose |
|-------|---------|
| `Users` | Login credentials for all roles |
| `Students` | Student personal records |
| `Subjects` | Subjects per class with total marks |
| `Results` | Marks entered by teachers |

---

## 🚀 How to Run

### Prerequisites
- Windows PC
- Visual Studio 2019 or later
- .NET desktop development workload installed

### Steps

1. Clone the repository
   ```bash
   git clone https://github.com/mujeeb-codes/Result-Management-System.git
   ```

2. Open Visual Studio → **Open a project or solution** → select `RMS.csproj`

3. Open **Tools → NuGet Package Manager → Package Manager Console** and run:
   ```
   Install-Package System.Data.SQLite.Core
   ```

4. Press **Ctrl + Shift + B** to build

5. Press **F5** to run

---

## 🔐 Default Login Credentials

| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `admin123` |
| Teacher | `teacher` | `teacher123` |
| Student | `student` | `student123` |

> **Note:** Student login username must match their Roll Number in the Students table.

---

## 📁 Project Structure

```
RMS/
├── Database/
│   └── DatabaseHelper.cs       # SQLite connection & queries
├── Forms/
│   ├── LoginForm.cs            # Login screen
│   ├── DashboardForm.cs        # Main window with sidebar
│   ├── HomePanel.cs            # Dashboard stats
│   ├── StudentsPanel.cs        # Student management
│   ├── SubjectsPanel.cs        # Subject management
│   ├── EnterMarksPanel.cs      # Mark entry with live grade preview
│   ├── ResultsPanel.cs         # View & print results
│   ├── MyResultPanel.cs        # Student personal result
│   └── UsersPanel.cs           # User management (Admin only)
├── Models/
│   └── GradeCalculator.cs      # Grade & percentage logic
├── Program.cs                  # Entry point
└── RMS.csproj                  # Project file
```

---

## 👨‍💻 Developer

**Abdul Mujeeb**  
Full-Stack & Mobile App Developer  
📍 Karachi, Pakistan  
🔗 [LinkedIn](https://linkedin.com/in/abdul-mujeebk) · [GitHub](https://github.com/mujeeb-codes)
