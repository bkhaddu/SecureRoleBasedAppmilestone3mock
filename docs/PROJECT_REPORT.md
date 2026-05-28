# Project Report: Secure Login and Role-Based Access in ASP.NET Core MVC

## 1. Project Title
Secure Login and Role-Based Access in an ASP.NET Core MVC Application

## 2. Objective
To implement a secure authentication and authorization system using ASP.NET Core Identity with role-based access control for `Admin` and `User` roles.

## 3. Tools and Technologies
- ASP.NET Core MVC (.NET 10)
- ASP.NET Core Identity (`UserManager`, `SignInManager`, roles)
- Entity Framework Core with SQLite
- Razor Views
- Data Protection API

## 4. Functional Requirements Implemented
1. Secure login page with username and password.
2. Authentication using `UserManager` and `SignInManager`.
3. Password hashing and secure storage via Identity.
4. Role assignment and role-based redirection:
   - `Admin` -> `AdminDashboard`
   - `User` -> `UserProfile`
5. Role-based authorization:
   - `Admin` page protected with `[Authorize(Roles = "Admin")]`.
6. CSRF protection using AntiForgeryToken.
7. HTTPS enforcement using `RequireHttps` and HTTPS redirection.
8. Access control handling:
   - Unauthorized `User` access to admin URL is redirected to `UserProfile` with the profile message.

## 5. Default Test Accounts
- Admin:
  - Username: `admin`
  - Password: `Admin@123`
- User:
  - Username: `user1`
  - Password: `User@123`

## 6. Execution Flow
1. User opens login page.
2. Credentials are validated through Identity.
3. If role is `Admin`, system redirects to `AdminDashboard`.
4. If role is `User`, system redirects to `UserProfile`.
5. If a `User` tries to access `/Admin/Dashboard`, access is denied and redirected to `UserProfile` message page.

## 7. Expected Output Messages
- Admin success message:
  - `Welcome, Admin! You have access to the Admin Dashboard.`
- User success message:
  - `Welcome, User! Here is your profile information.`
- Access denied message page text (when shown):
  - `Access Denied: You do not have permission to view this page.`

## 8. Proof of Execution (Screenshots)

### 8.1 Admin Dashboard
![Admin Dashboard](/C:/Users/bkhad/Documents/Codex/2026-05-28/files-mentioned-by-the-user-problem/SecureRoleBasedApp/docs/screenshots/admin-dashboard.jpg)

### 8.2 User Dashboard
![User Dashboard](/C:/Users/bkhad/Documents/Codex/2026-05-28/files-mentioned-by-the-user-problem/SecureRoleBasedApp/docs/screenshots/user-dashboard.jpg)

### 8.3 User Denied Access to Admin Panel
![User Denied Access](/C:/Users/bkhad/Documents/Codex/2026-05-28/files-mentioned-by-the-user-problem/SecureRoleBasedApp/docs/screenshots/user-denied-access.jpg)

### 8.4 User Redirected to User Profile
![User Redirected](/C:/Users/bkhad/Documents/Codex/2026-05-28/files-mentioned-by-the-user-problem/SecureRoleBasedApp/docs/screenshots/user-redirected.jpg)

## 9. Conclusion
The project successfully demonstrates secure authentication, role-based authorization, and secure MVC practices (CSRF protection, HTTPS, and protected data handling). All required scenarios were implemented and verified with proof screenshots.
