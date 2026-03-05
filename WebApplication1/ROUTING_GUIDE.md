# Controller Routing Guide - Updated with Unique Table Data

## ✅ Updated Controller Structure with Proper Data

Your application now has **7 separate controllers** with **unique table data** for each:

### 1. **DepartmentController** 
- **Route**: `/Department/`
- **Table Data**: Department information (ID, Name, Created/Modified dates)
- **Actions**: 
  - `Index` - Main department page
  - `DeptTable` - Department table view
  - `Create`, `Edit`, `Delete`, `Details` - CRUD operations

### 2. **MeetingsController**
- **Route**: `/Meetings/`
- **Table Data**: Meeting records (Meeting ID, Date, Department, Type, Venue, Status)
- **Sample Data**: MTG001-MTG008 with different departments and statuses
- **Actions**:
  - `Index` - Meetings table with proper meeting data
  - `Schedule` - Meeting scheduling
  - `Minutes` - Meeting minutes
  - `Create`, `Edit`, `Delete`, `Details` - CRUD operations

### 3. **StaffsController**
- **Route**: `/Staffs/`
- **Table Data**: Staff information (Staff ID, Name, Department, Mobile, Email, Position)
- **Sample Data**: STF001-STF008 with different departments and roles
- **Actions**:
  - `Index` - Staff table with employee data
  - `Profile` - Staff profiles
  - `Assignments` - Staff assignments
  - `Create`, `Edit`, `Delete`, `Details` - CRUD operations

### 4. **MembersController**
- **Route**: `/Members/`
- **Table Data**: Meeting members (Member ID, Meeting ID, Staff Name, Role, Attendance)
- **Sample Data**: MEM001-MEM008 with attendance tracking and roles
- **Actions**:
  - `Index` - Members table with meeting participation data
  - `Attendance` - Member attendance tracking
  - `Roles` - Member roles management
  - `Create`, `Edit`, `Delete`, `Details` - CRUD operations

### 5. **MeetingVenuesController**
- **Route**: `/MeetingVenues/`
- **Table Data**: Venue information (Venue ID, Name, Capacity, Location, Equipment, Status)
- **Sample Data**: VEN001-VEN008 with different room types and availability
- **Actions**:
  - `Index` - Venues table with room booking data
  - `Availability` - Venue availability checking
  - `Booking` - Venue booking system
  - `Create`, `Edit`, `Delete`, `Details` - CRUD operations

### 6. **MeetingTypesController**
- **Route**: `/MeetingTypes/`
- **Table Data**: Meeting types (Type ID, Name, Description, Duration, Frequency, Status)
- **Sample Data**: TYP001-TYP008 with different meeting categories
- **Actions**:
  - `Index` - Meeting types with templates and categories
  - `Categories` - Type categories management
  - `Templates` - Meeting templates
  - `Create`, `Edit`, `Delete`, `Details` - CRUD operations

### 7. **AlertsController**
- **Route**: `/Alerts/`
- **Table Data**: System alerts (Alert ID, Type, Message, Priority, Date, Status)
- **Sample Data**: ALT001-ALT008 with different alert types and priorities
- **Actions**:
  - `Index` - Alerts/notifications dashboard
  - `Create`, `Edit`, `Delete`, `Details` - CRUD operations

## 🔄 URL Changes

**OLD URLs** (all under Department with same generic data):
- `/Department/Meetings` → **NEW**: `/Meetings/Index` ✅ **Unique meeting data**
- `/Department/Staff` → **NEW**: `/Staffs/Index` ✅ **Unique staff data**
- `/Department/Member` → **NEW**: `/Members/Index` ✅ **Unique member data**
- `/Department/MeetingVenue` → **NEW**: `/MeetingVenues/Index` ✅ **Unique venue data**
- `/Department/MeetType` → **NEW**: `/MeetingTypes/Index` ✅ **Unique type data**

**New URLs**:
- `/Alerts/Index` ✅ **Unique alerts data**

## 📊 Table Data Summary

Each controller now displays **relevant, unique data**:

- **Meetings**: Shows actual meeting schedules with dates, departments, and statuses
- **Staff**: Shows employee information with contact details and positions
- **Members**: Shows meeting participation with attendance tracking
- **Venues**: Shows room availability with capacity and equipment details
- **Types**: Shows meeting categories with duration and frequency
- **Alerts**: Shows system notifications with priorities and timestamps

## 📁 View Structure

All views now have **unique table structures**:
```
Views/
├── Alerts/
│   └── Index.cshtml (Alert management data)
├── Department/
│   └── DeptTable.cshtml (Department data)
├── Meetings/
│   └── Index.cshtml (Meeting schedule data)
├── Staffs/
│   └── Index.cshtml (Employee data)
├── Members/
│   └── Index.cshtml (Meeting participation data)
├── MeetingVenues/
│   └── Index.cshtml (Room booking data)
└── MeetingTypes/
    └── Index.cshtml (Meeting category data)
```

## 🎯 Benefits

1. **Unique Data**: Each table shows relevant, specific information
2. **Clean URLs**: Each entity has its own route
3. **Better Organization**: Related functionality grouped together
4. **Realistic Data**: Sample data reflects real-world usage
5. **Scalability**: Easy to add new features to specific controllers
6. **Maintainability**: Smaller, focused controllers with proper data
7. **RESTful Design**: Follows MVC best practices