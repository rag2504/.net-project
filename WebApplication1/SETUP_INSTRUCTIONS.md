# MOM System - Setup Instructions

## Prerequisites
- Visual Studio 2022 or later
- SQL Server (LocalDB, Express, or Full version)
- .NET 10.0 SDK

## Database Setup

### Step 1: Create Database
1. Open SQL Server Management Studio (SSMS)
2. Connect to your SQL Server instance
3. Run the following command to create the database:
```sql
CREATE DATABASE MOM_Database;
GO
```

### Step 2: Run SQL Setup Script
1. Open the file `WebApplication1/SQL_Setup.sql`
2. Execute the entire script in SSMS
3. This will create all tables including:
   - MOM_Users (for authentication)
   - MOM_Department
   - MOM_MeetingType
   - MOM_MeetingVenue
   - MOM_Meetings
   - MOM_Staff
   - MOM_MeetingMember

### Step 3: Verify Default User
The script creates a default admin user:
- Username: `admin`
- Password: `admin123`

## Application Configuration

### Step 1: Update Connection String
1. Open `appsettings.json`
2. Update the connection string if needed:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

For SQL Server Express, use:
```
Server=localhost\\SQLEXPRESS;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;
```

For SQL Server with credentials:
```
Server=localhost;Database=MOM_Database;User Id=your_username;Password=your_password;TrustServerCertificate=True;
```

### Step 2: Restore NuGet Packages
1. Open the solution in Visual Studio
2. Right-click on the solution
3. Select "Restore NuGet Packages"
4. Wait for packages to download

### Step 3: Build the Solution
1. Press `Ctrl+Shift+B` or
2. Go to Build > Build Solution
3. Ensure there are no errors

## Running the Application

### Step 1: Start the Application
1. Press `F5` or click the "Run" button in Visual Studio
2. The application will open in your default browser
3. You should see the Login page

### Step 2: Login
1. Use the default credentials:
   - Username: `admin`
   - Password: `admin123`
2. Click "Login"
3. You will be redirected to the Dashboard

### Step 3: Create New User (Optional)
1. Click "Register here" on the login page
2. Fill in the registration form
3. After successful registration, login with your new credentials

## Features

### Authentication
- ✅ Login/Logout functionality
- ✅ User registration
- ✅ Password hashing (SHA256)
- ✅ Session management
- ✅ Protected routes (requires login)

### CRUD Operations
All sections have full Create, Read, Update, Delete functionality:

1. **Department**
   - Add new departments
   - Edit existing departments
   - Delete departments
   - View all departments

2. **Meeting Types**
   - Add meeting types with remarks
   - Edit meeting types
   - Delete meeting types
   - View all meeting types

3. **Meeting Venues**
   - Add venues
   - Edit venues
   - Delete venues
   - View all venues

4. **Staff**
   - Add staff members with department assignment
   - Edit staff information
   - Delete staff
   - View all staff with email and mobile

5. **Meetings**
   - Create meetings with date, venue, type, and department
   - Edit meeting details
   - Delete meetings
   - View all meetings

6. **Meeting Members**
   - Assign staff to meetings
   - Track attendance (Present/Absent)
   - Add remarks
   - Edit member details
   - Remove members from meetings

## Navigation

After login, use the sidebar to navigate:
- 🏢 Department
- 🔔 Alerts
- 📅 Meetings
- 👥 Staffs
- 👤 Members
- 📍 Meeting Venues
- 🏷️ Meeting Types

## Troubleshooting

### Cannot connect to database
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database `MOM_Database` exists
- Test connection in SSMS first

### Login not working
- Verify MOM_Users table exists
- Check if default user was created
- Try registering a new user

### Pages redirect to login
- This is normal behavior - all pages require authentication
- Login first to access the application

### Delete operations fail
- Check for foreign key constraints
- Delete child records first (e.g., delete staff before deleting department)

## Default Credentials
- Username: `admin`
- Password: `admin123`

## Security Notes
- Change default admin password after first login
- Connection string uses Windows Authentication by default
- Passwords are hashed using SHA256
- All routes except Login/Register require authentication

## Support
For issues or questions, check:
1. Database connection is working
2. All tables are created
3. NuGet packages are restored
4. Application is running on correct port
