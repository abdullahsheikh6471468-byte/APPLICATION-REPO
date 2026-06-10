# Yaadgar Event Planner

**Making Every Moment Unforgettable**

---

## 📋 Project Information

- **Project Name:** Yaadgar Event Planner
- **Student Name:** Muhammad Abdullah
- **Roll Number:** 2025-GA-118
- **Application Type:** Windows Forms Desktop Application
- **Technology:** C# .NET Framework 4.7.2

---

## 📝 Project Description

Yaadgar Event Planner is a comprehensive event booking and management system designed to streamline the process of planning and organizing events. The application provides a dual-portal system that caters to both administrators and customers, enabling efficient event management and seamless booking experiences.

The name "Yaadgar" (یادگار) means "memorable" in Urdu, reflecting the application's mission to create unforgettable event experiences.

---

## ✨ Key Features

### Admin Portal
- **User Management:** View, manage, and oversee customer profiles
- **Booking Administration:** Monitor and manage all event bookings
- **Event Operations:** Full control over event management and operations
- **Dashboard Analytics:** Real-time insights into system activity
- **Secure Authentication:** Admin login with validation

### Customer Portal
- **User Registration:** Easy sign-up process for new customers
- **User Authentication:** Secure login system for existing customers
- **Event Booking:** Browse and book available events
- **Personal Dashboard:** View booking history and manage reservations
- **Profile Management:** Update customer information

### General Features
- **Elegant UI Design:** Premium gold and cream color scheme for a sophisticated look
- **Responsive Layout:** User-friendly interface with intuitive navigation
- **Data Validation:** Input validation for all user entries
- **Persistent Storage:** MySQL database integration for reliable data management

---

## 🛠️ Technology Stack

### Frontend
- **Framework:** Windows Forms (.NET Framework 4.7.2)
- **Language:** C#
- **UI Components:** Custom controls with theme support

### Backend
- **Database:** MySQL 9.7.0
- **ORM/Data Access:** Direct ADO.NET implementation
- **Architecture:** 3-Layer Architecture (Presentation, Business Logic, Data Access)

### Dependencies
- **MySql.Data:** 9.7.0 (Database connectivity)
- **BouncyCastle.Cryptography:** 2.6.2 (Security and encryption)
- **Google.Protobuf:** 3.32.0 (Protocol buffer support)
- **System.Configuration.ConfigurationManager:** 8.0.0 (Configuration management)

---

## 📂 Project Structure

```
application/
├── MainForm.cs                      # Main entry point with portal selection
├── AdminDashboardForm.cs            # Admin dashboard interface
├── AdminLoginForm.cs                # Admin authentication form
├── CustomerDashboardForm.cs         # Customer dashboard interface
├── CustomerLoginForm.cs             # Customer login form
├── CustomerRegisterForm.cs          # Customer registration form
├── AppTheme.cs                      # Centralized theme and styling
├── DatabaseHelper.cs                # Database connection management
│
├── Models/
│   ├── User.cs                      # User entity model
│   └── Booking.cs                   # Booking entity model
│
├── Services/
│   ├── UserService.cs               # User business logic
│   ├── BookingService.cs            # Booking business logic
│   └── ValidationService.cs         # Input validation logic
│
├── Repositories/
│   ├── UserRepository.cs            # User data access
│   └── BookingRepository.cs         # Booking data access
│
├── UI/
│   ├── AdminUI.cs                   # Admin UI utilities
│   └── UserUI.cs                    # Customer UI utilities
│
├── Properties/
│   └── AssemblyInfo.cs              # Assembly metadata
│
└── App.config                       # Application configuration file
```

---

## 🚀 Getting Started

### Prerequisites
- **Visual Studio 2022** or later (or Visual Studio Code with C# extension)
- **.NET Framework 4.7.2** or higher
- **MySQL Server** (for database)
- **NuGet Package Manager**

### Installation Steps

1. **Clone or Extract the Project**
   ```bash
   unzip New_Compressed__zipped__Folder.zip
   cd application
   ```

2. **Open the Project**
   - Open `application.csproj` in Visual Studio
   - Alternatively, open `application.slnx` (Visual Studio 2022 project format)

3. **Restore NuGet Packages**
   - Right-click the project in Solution Explorer
   - Select "Restore NuGet Packages"
   - Or use Package Manager Console: `Update-Package -Reinstall`

4. **Configure Database Connection**
   - Open `DatabaseHelper.cs`
   - Update the connection string with your MySQL server details:
     ```csharp
     Server=your_server;Database=yaadgar_events;User Id=your_user;Password=your_password;
     ```

5. **Create Database**
   - Run the database initialization script (if provided)
   - Or manually create tables for Users and Bookings

6. **Build the Project**
   - Press `Ctrl + Shift + B` or go to Build → Build Solution
   - Ensure there are no compilation errors

7. **Run the Application**
   - Press `F5` or click the Start button
   - The Main Portal will appear with Admin and Customer options

---

## 💻 Usage Guide

### For Administrators
1. Click "Enter Admin Panel" from the main screen
2. Login with admin credentials
3. Access the admin dashboard to:
   - Manage user accounts
   - Review and process bookings
   - Monitor event operations
   - View system analytics

### For Customers
1. Click "Login / Sign Up" from the main screen
2. **New Users:** Click "Register" and create an account
3. **Existing Users:** Login with your credentials
4. In the customer dashboard:
   - View available events
   - Make new bookings
   - Track booking status
   - Manage your profile

---

## 🎨 Design Highlights

- **Color Scheme:** Gold (#D4AF37) and Cream (#FFFDD0) for an elegant aesthetic
- **Typography:** Georgia and Segoe UI fonts for professional appearance
- **UI Elements:** Custom-styled cards, buttons, and panels
- **Responsive Design:** Adaptive layouts for different screen sizes
- **Theme Consistency:** Unified theme management across all forms

---

## 🔒 Security Features

- **Input Validation:** All user inputs are validated before processing
- **Secure Authentication:** Password validation and user verification
- **Parameterized Queries:** Protection against SQL injection attacks
- **Encryption Support:** BouncyCastle library for secure data handling

---

## 📊 Database Schema

### Users Table
- UserID (Primary Key)
- Username
- Email
- Password
- Full Name
- Phone Number
- Registration Date
- Account Status

### Bookings Table
- BookingID (Primary Key)
- UserID (Foreign Key)
- Event Details
- Booking Date
- Event Date
- Status
- Amount
- Created At

---

## 🐛 Troubleshooting

### Common Issues

**Issue:** MySQL connection error
- **Solution:** Verify MySQL server is running and connection string is correct

**Issue:** Missing NuGet packages
- **Solution:** Right-click project → Restore NuGet Packages

**Issue:** Design-time errors in Visual Studio
- **Solution:** Close and reopen the .cs files, or rebuild the solution

**Issue:** Forms not displaying correctly
- **Solution:** Check theme colors in AppTheme.cs and ensure all controls are properly initialized

---

## 📚 Learning Outcomes

This project demonstrates proficiency in:
- **Windows Forms Development:** Building desktop GUI applications
- **C# OOP Concepts:** Classes, inheritance, encapsulation, polymorphism
- **3-Layer Architecture:** Separation of concerns and maintainable code structure
- **Database Integration:** MySQL connectivity and data persistence
- **UI Design:** Theme management and responsive layouts
- **Form Navigation:** Multi-form applications with dialog management
- **Input Validation:** Implementing business logic validation
- **Code Organization:** Namespace management and proper file structure

---

## 📄 License

This project is created as an academic assignment for educational purposes.

---

## 📧 Contact Information

**Student:** Muhammad Abdullah  
**Roll Number:** 2025-GA-118  
**Location:** Lahore, Pakistan

---

## ✅ Checklist for Submission

- [x] Project compiles without errors
- [x] All forms are functional
- [x] Database connectivity is configured
- [x] Admin and Customer portals are operational
- [x] Input validation is implemented
- [x] UI theme is consistently applied
- [x] Code is well-organized
- [x] README documentation is complete

---

**Last Updated:** June 2025  
**Version:** 1.0

---

*"Making Every Moment Unforgettable"* 🎉
