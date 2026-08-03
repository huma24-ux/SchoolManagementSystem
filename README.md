# Smart School Management System (ASP.NET Core MVC, .NET 9)

## Kya Included Hai
- Full Identity Authentication (Roles: Admin, Teacher, Student)
- Student Management (CRUD, photo upload, search, pagination)
- Teacher Management (CRUD, photo upload, subjects)
- Class & Subject management
- Attendance system (mark daily, per-class, history)
- Exam scheduling + Result/marks entry with auto grade calculation
- Fee management (due/paid tracking, status)
- Admin Dashboard with live stats + Reports
- White & Blue Bootstrap 5 theme with CSS animations (fade-in, slide-in, hover, collapsible sidebar)

## Setup Steps (Visual Studio 2022)
1. Extract zip, open `SchoolManagementSystem.sln`
2. NuGet packages restore honge automatically
3. Package Manager Console mein:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
4. F5 dabayein — DB `SchoolManagementDB` auto-create ho jaayegi (DESKTOP-SU0R9VN, Windows Authentication)
5. Default Admin login: **admin@school.com / Admin@123**

## Website Flow
1. **Login/Register** (`/Account/Login`) — role select karke Student/Teacher/Admin bante hain
2. **Home** (`/Home/Index`) — role ke hisab se quick-access cards
3. **Admin Dashboard** (`/Admin/Dashboard`) — live stats: students, teachers, fees, attendance today, upcoming exams
4. **Classes/Subjects** (`/Admin/Classes`, `/Admin/Subjects`) — pehle class aur subject banayein
5. **Students/Teachers** (`/Student`, `/Teacher`) — record add karein, class assign karein
6. **Attendance** (`/Attendance`) — class + date select karke daily attendance mark karein
7. **Exams** (`/Exam`) — exam schedule karein (class+subject wise), phir "Marks" button se Result entry
8. **Results** (`/Result`) — exam select karke result list dekhein, ya student ka poora report card
9. **Fees** (`/Fee`, Admin only) — student ki fee due/paid track karein
10. **Reports** (`/Admin/Reports`) — class-wise strength aur fee collection summary

## Connection String
`appsettings.json` mein DESKTOP-SU0R9VN, Windows Authentication (Trusted_Connection) set hai — hospital project jaisa hi.
