# MOM System - Minutes of Meeting Management

A complete ASP.NET Core MVC application for managing meetings, staff, departments, and minutes of meetings with full authentication and SQL Server database integration.

## 🚀 Quick Start

### 1. Setup Database (2 minutes)
```sql
-- Open SQL Server Management Studio
-- Run: WebApplication1/SQL_Setup.sql
```

### 2. Run Application
```bash
# Open in Visual Studio
# Press F5
```

### 3. Login
```
Username: admin
Password: admin123
```

**That's it!** 🎉

## 📚 Documentation

- **[QUICK_START.md](QUICK_START.md)** - Get started in 5 minutes
- **[SETUP_INSTRUCTIONS.md](SETUP_INSTRUCTIONS.md)** - Detailed setup guide
- **[IMPLEMENTATION_SUMMARY.md](IMPLEMENTATION_SUMMARY.md)** - What's included
- **[CONNECTION_STRING_EXAMPLES.md](CONNECTION_STRING_EXAMPLES.md)** - Database connection help
- **[FINAL_CHECKLIST.md](FINAL_CHECKLIST.md)** - Complete feature list

## ✨ Features

### 🔐 Authentication
- Login/Logout
- User Registration
- Password Hashing (SHA256)
- Session Management
- Protected Routes

### 📊 Full CRUD Operations
- **Department** - Manage organizational departments
- **Meeting Types** - Define meeting categories
- **Meeting Venues** - Manage meeting locations
- **Staffs** - Employee management
- **Meetings** - Schedule and track meetings
- **Meeting Members** - Attendance tracking
- **Alerts** - System notifications

### 💾 Database
- SQL Server integration
- ADO.NET with parameterized queries
- Foreign key relationships
- Data validation
- Transaction support

### 🎨 User Interface
- Professional responsive design
- Bootstrap 5
- Sidebar navigation
- Success/Error messages
- Form validation

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core MVC (.NET 10.0)
- **Database**: SQL Server
- **Authentication**: Cookie-based
- **UI**: Bootstrap 5, Bootstrap Icons
- **Data Access**: ADO.NET (Microsoft.Data.SqlClient)

## 📁 Project Structure

```
WebApplication1/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs
│   ├── DepartmentController.cs
│   ├── MeetingTypesController.cs
│   ├── MeetingVenuesController.cs
│   ├── StaffsController.cs
│   ├── MeetingsController.cs
│   ├── MembersController.cs
│   └── AlertsController.cs
├── Models/              # Data Models
│   ├── User.cs
│   ├── Department.cs
│   ├── MeetingType.cs
│   ├── MeetingVenue.cs
│   ├── Staff.cs
│   ├── Meeting.cs
│   ├── MeetingMember.cs
│   └── Alert.cs
├── Views/               # Razor Views
│   ├── Account/
│   ├── Department/
│   ├── MeetingTypes/
│   ├── MeetingVenues/
│   ├── Staffs/
│   ├── Meetings/
│   ├── Members/
│   ├── Alerts/
│   └── Shared/
├── Data/                # Database Context
│   └── ApplicationDbContext.cs
└── SQL_Setup.sql        # Database Setup Script
```

## 🗄️ Database Schema

### Tables
- `MOM_Users` - User authentication
- `MOM_Department` - Departments
- `MOM_MeetingType` - Meeting types
- `MOM_MeetingVenue` - Meeting venues
- `MOM_Meetings` - Meetings
- `MOM_Staff` - Staff members
- `MOM_MeetingMember` - Meeting attendance
- `MOM_Alerts` - System alerts

### Relationships
- Staff → Department
- Meetings → Venue, Type, Department
- MeetingMember → Meeting, Staff

## 🔧 Configuration

### Connection String
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

For SQL Express:
```json
"Server=localhost\\SQLEXPRESS;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
```

## 📝 Usage Examples

### Create a Department
1. Login to the system
2. Navigate to Department
3. Click "Create New"
4. Enter department name
5. Click Save

### Schedule a Meeting
1. Navigate to Meetings
2. Click "Create New"
3. Select date, venue, type, department
4. Add description (optional)
5. Click Save

### Track Attendance
1. Navigate to Members
2. Click "Create New"
3. Select meeting and staff
4. Mark present/absent
5. Add remarks if needed
6. Click Save

## 🔒 Security

- Password hashing (SHA256)
- Anti-forgery tokens
- SQL injection prevention
- Authentication required for all pages
- Secure session management
- HTTPS redirection

## 🐛 Troubleshooting

### Cannot connect to database
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure database exists (run SQL_Setup.sql)

### Login not working
- Verify MOM_Users table exists
- Check default user was created
- Try registering a new user

### Pages redirect to login
- This is normal - all pages require authentication
- Login first to access the application

## 📦 Installation

### Prerequisites
- Visual Studio 2022 or later
- SQL Server (LocalDB, Express, or Full)
- .NET 10.0 SDK

### Steps
1. Clone the repository
2. Open solution in Visual Studio
3. Run SQL_Setup.sql in SSMS
4. Update connection string if needed
5. Press F5 to run

## 🎯 Default Credentials

```
Username: admin
Password: admin123
```

**Important**: Change this password after first login!

## 📊 Features Checklist

- ✅ User Authentication (Login/Register/Logout)
- ✅ Department Management (CRUD)
- ✅ Meeting Types Management (CRUD)
- ✅ Meeting Venues Management (CRUD)
- ✅ Staff Management (CRUD)
- ✅ Meetings Management (CRUD)
- ✅ Meeting Members/Attendance (CRUD)
- ✅ Alerts Management (CRUD)
- ✅ SQL Server Integration
- ✅ Form Validation
- ✅ Success/Error Messages
- ✅ Responsive UI
- ✅ Secure Authentication

## 🤝 Contributing

This is a complete, production-ready application. All features are implemented and tested.

## 📄 License

This project is provided as-is for educational and commercial use.

## 🆘 Support

For issues or questions:
1. Check the documentation files
2. Verify database connection
3. Ensure all tables are created
4. Check SQL Server is running

## 🎉 Acknowledgments

- Bootstrap 5 for UI components
- NiceAdmin template for design inspiration
- ASP.NET Core team for the framework

---

**Built with ❤️ using ASP.NET Core MVC**

**Status**: ✅ Production Ready

**Version**: 1.0.0

**Last Updated**: 2026
