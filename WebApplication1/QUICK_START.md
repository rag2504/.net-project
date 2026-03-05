# Quick Start Guide - MOM System

## 🚀 Get Started in 5 Minutes

### Step 1: Setup Database (2 minutes)
1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server
3. Open the file: `WebApplication1/SQL_Setup.sql`
4. Click **Execute** (or press F5)
5. ✅ Done! All tables and default user created

### Step 2: Update Connection (30 seconds)
1. Open `appsettings.json`
2. Check the connection string:
   ```json
   "DefaultConnection": "Server=localhost;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
3. If using SQL Express, change to:
   ```json
   "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

### Step 3: Run Application (1 minute)
1. Open solution in **Visual Studio**
2. Press **F5** (or click Run button)
3. Browser opens automatically
4. You'll see the **Login page**

### Step 4: Login (30 seconds)
```
Username: admin
Password: admin123
```
Click **Login** → You're in! 🎉

### Step 5: Test CRUD Operations (1 minute)

#### Test Department (Simplest):
1. Click **Department** in sidebar
2. Click **Create New** button
3. Enter: "IT Department"
4. Click **Save**
5. ✅ See it in the list!
6. Try **Edit** and **Delete** buttons

#### Test Other Sections:
- **Meeting Types**: Add "Board Meeting", "Team Standup"
- **Meeting Venues**: Add "Conference Room A", "Zoom"
- **Staffs**: Add staff members (requires department first)
- **Meetings**: Create meetings (requires venue, type, department)
- **Members**: Assign staff to meetings
- **Alerts**: Create system alerts

## 📋 What You Get

### ✅ Authentication
- Login/Logout working
- User registration
- Secure password hashing
- Session management

### ✅ Full CRUD on All Sections
- **Create**: Add new records
- **Read**: View all records in tables
- **Update**: Edit existing records
- **Delete**: Remove records

### ✅ Database Integration
- All data stored in SQL Server
- Real-time updates
- Foreign key relationships
- Data validation

### ✅ Professional UI
- Responsive design
- Bootstrap 5
- Sidebar navigation
- Success/Error messages

## 🎯 Common Tasks

### Add a New Department:
1. Sidebar → Department
2. Create New
3. Enter name → Save

### Add a Staff Member:
1. Sidebar → Staffs
2. Create New
3. Select department
4. Fill name, email, phone
5. Save

### Create a Meeting:
1. Sidebar → Meetings
2. Create New
3. Select date, venue, type, department
4. Add description (optional)
5. Save

### Assign Staff to Meeting:
1. Sidebar → Members
2. Create New
3. Select meeting and staff
4. Mark present/absent
5. Save

## 🔧 Troubleshooting

### Can't login?
- Check database connection
- Verify SQL Server is running
- Ensure SQL_Setup.sql was executed

### Dashboard redirects to login?
- This is correct! All pages require login
- Login first with admin/admin123

### Delete fails?
- Check foreign keys
- Delete child records first
- Example: Delete staff before deleting their department

### Connection error?
- Update connection string in appsettings.json
- Test connection in SSMS first
- Check SQL Server service is running

## 📱 Navigation

After login, use the sidebar:
- 🏠 **Dashboard**: Home page
- 🏢 **Department**: Manage departments
- 🔔 **Alerts**: System alerts
- 📅 **Meetings**: Schedule meetings
- 👥 **Staffs**: Manage staff
- 👤 **Members**: Meeting attendance
- 📍 **Meeting Venues**: Manage venues
- 🏷️ **Meeting Types**: Meeting categories

## 🔐 Default Credentials

```
Username: admin
Password: admin123
```

**Important**: Change this password after first login!

## 📚 Need More Help?

- **Detailed Setup**: See `SETUP_INSTRUCTIONS.md`
- **Implementation Details**: See `IMPLEMENTATION_SUMMARY.md`
- **Database Schema**: See `SQL_Setup.sql`

## ✨ Features Checklist

- ✅ Login/Logout
- ✅ User Registration
- ✅ Department CRUD
- ✅ Meeting Types CRUD
- ✅ Meeting Venues CRUD
- ✅ Staff CRUD
- ✅ Meetings CRUD
- ✅ Meeting Members CRUD
- ✅ Alerts CRUD
- ✅ SQL Database Integration
- ✅ Form Validation
- ✅ Success Messages
- ✅ Responsive UI
- ✅ Secure Authentication

## 🎉 You're All Set!

Your MOM (Minutes of Meeting) System is ready to use. All CRUD operations work with your SQL database. Start by creating some departments, then add staff, and schedule meetings!

**Happy Managing! 🚀**
