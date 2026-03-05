# Visual Guide - MOM System

## 🎨 User Journey

### 1. First Visit → Login Page
```
┌─────────────────────────────────────┐
│         🔐 MOM System               │
│      Sign in to your account        │
│                                     │
│  Username: [____________]           │
│  Password: [____________]           │
│                                     │
│         [Login Button]              │
│                                     │
│  Don't have an account? Register    │
│  Default: admin / admin123          │
└─────────────────────────────────────┘
```

### 2. After Login → Dashboard
```
┌──────────┬──────────────────────────────┐
│ Sidebar  │      Main Content            │
│          │                              │
│ 🏠 Dash  │   Welcome to MOM System      │
│ 🏢 Dept  │                              │
│ 🔔 Alert │   [Dashboard Content]        │
│ 📅 Meet  │                              │
│ 👥 Staff │                              │
│ 👤 Memb  │                              │
│ 📍 Venue │                              │
│ 🏷️ Type  │                              │
│          │                              │
└──────────┴──────────────────────────────┘
```

### 3. Department List View
```
┌─────────────────────────────────────────────┐
│  Department                                 │
│  [+ Create New]                             │
│                                             │
│  ┌──────────────────────────────────────┐  │
│  │ ID │ Name        │ Actions          │  │
│  ├────┼─────────────┼──────────────────┤  │
│  │ 1  │ IT Dept     │ [Edit] [Delete] │  │
│  │ 2  │ HR Dept     │ [Edit] [Delete] │  │
│  │ 3  │ Finance     │ [Edit] [Delete] │  │
│  └──────────────────────────────────────┘  │
└─────────────────────────────────────────────┘
```

### 4. Create Department Form
```
┌─────────────────────────────────────┐
│  Create Department                  │
│                                     │
│  Department Name:                   │
│  [_____________________________]    │
│                                     │
│  [Save]  [Back to List]             │
└─────────────────────────────────────┘
```

### 5. Success Message
```
┌─────────────────────────────────────┐
│  ✅ Department created successfully! │
└─────────────────────────────────────┘
```

## 🔄 CRUD Flow Diagram

### Department CRUD Flow
```
                    [Index/List]
                         │
        ┌────────────────┼────────────────┐
        │                │                │
    [Create]         [Edit]          [Delete]
        │                │                │
    [Form]           [Form]          [Confirm]
        │                │                │
    [Save]           [Save]          [Execute]
        │                │                │
        └────────────────┴────────────────┘
                         │
                  [Back to Index]
                  [Success Message]
```

## 📊 Data Flow

### Login Flow
```
User Input → Controller → Database → Validation
                                         │
                                    ┌────┴────┐
                                Valid      Invalid
                                  │           │
                            Dashboard    Error Message
```

### Create Record Flow
```
Form Input → Validation → Controller → SQL Insert → Database
                │                                      │
            Invalid                                Success
                │                                      │
          Show Errors                          Redirect to List
                                              Show Success Message
```

### Edit Record Flow
```
Click Edit → Load Data → Show Form → User Edits → Save
                                                     │
                                              SQL Update
                                                     │
                                              Redirect to List
                                              Success Message
```

### Delete Record Flow
```
Click Delete → Confirm → SQL Delete → Database
                                         │
                                    Redirect to List
                                    Success Message
```

## 🗂️ Navigation Structure

```
MOM System
│
├── 🔐 Login/Register (Public)
│   ├── Login Page
│   └── Register Page
│
└── 📱 Main Application (Protected)
    │
    ├── 🏠 Dashboard
    │   └── Home/Index
    │
    ├── 🏢 Department
    │   ├── List
    │   ├── Create
    │   ├── Edit
    │   └── Delete
    │
    ├── 🔔 Alerts
    │   ├── List
    │   ├── Create
    │   ├── Edit
    │   └── Delete
    │
    ├── 📅 Meetings
    │   ├── List
    │   ├── Create (with dropdowns)
    │   ├── Edit
    │   └── Delete
    │
    ├── 👥 Staffs
    │   ├── List
    │   ├── Create (with department)
    │   ├── Edit
    │   └── Delete
    │
    ├── 👤 Members
    │   ├── List
    │   ├── Create (with meeting & staff)
    │   ├── Edit
    │   └── Delete
    │
    ├── 📍 Meeting Venues
    │   ├── List
    │   ├── Create
    │   ├── Edit
    │   └── Delete
    │
    └── 🏷️ Meeting Types
        ├── List
        ├── Create
        ├── Edit
        └── Delete
```

## 🎯 User Actions Map

### For Each Section:
```
┌─────────────────────────────────────┐
│         Section Name                │
├─────────────────────────────────────┤
│                                     │
│  📋 View All Records                │
│      ↓                              │
│  ➕ Create New                      │
│      ↓                              │
│  ✏️ Edit Existing                   │
│      ↓                              │
│  🗑️ Delete Record                   │
│      ↓                              │
│  ✅ Success Message                 │
│                                     │
└─────────────────────────────────────┘
```

## 🔗 Database Relationships Visual

```
┌──────────────┐
│  Department  │
└──────┬───────┘
       │
       ├─────────────┐
       │             │
       ▼             ▼
┌──────────┐   ┌──────────┐
│  Staff   │   │ Meetings │
└────┬─────┘   └────┬─────┘
     │              │
     │    ┌─────────┼─────────┐
     │    │         │         │
     │    ▼         ▼         ▼
     │  Venue     Type    Department
     │
     └──────┐
            │
            ▼
    ┌───────────────┐
    │ MeetingMember │
    └───────────────┘
            │
            ▼
        Meeting
```

## 📱 Responsive Layout

### Desktop View
```
┌────────────────────────────────────────────┐
│  Header [Logo] [Search] [Profile] [Logout] │
├──────────┬─────────────────────────────────┤
│          │                                 │
│ Sidebar  │      Main Content Area          │
│          │                                 │
│ Menu 1   │  ┌──────────────────────────┐  │
│ Menu 2   │  │                          │  │
│ Menu 3   │  │     Content Here         │  │
│ Menu 4   │  │                          │  │
│ Menu 5   │  └──────────────────────────┘  │
│          │                                 │
├──────────┴─────────────────────────────────┤
│              Footer                         │
└────────────────────────────────────────────┘
```

### Mobile View
```
┌──────────────────┐
│ ☰ [Logo] [User] │
├──────────────────┤
│                  │
│  Main Content    │
│                  │
│  ┌────────────┐  │
│  │            │  │
│  │  Content   │  │
│  │            │  │
│  └────────────┘  │
│                  │
├──────────────────┤
│     Footer       │
└──────────────────┘
```

## 🎨 Color Scheme

### Login/Register Pages
- Background: Purple gradient (#667eea → #764ba2)
- Card: White with shadow
- Buttons: Purple gradient
- Text: Dark gray (#333)

### Main Application
- Sidebar: Dark blue (#012970)
- Header: White
- Content: Light gray background
- Buttons: Bootstrap primary blue
- Success: Green
- Error: Red
- Warning: Yellow

## 📋 Form Elements

### Standard Form
```
┌─────────────────────────────────────┐
│  Field Label:                       │
│  [Input Field________________]      │
│  ⚠️ Validation message (if error)   │
│                                     │
│  Dropdown Label:                    │
│  [Select Option ▼]                  │
│                                     │
│  Checkbox:                          │
│  ☐ Option text                      │
│                                     │
│  [Save Button] [Cancel Button]      │
└─────────────────────────────────────┘
```

### Form with Validation
```
┌─────────────────────────────────────┐
│  Department Name: *                 │
│  [IT Department_______________]     │
│  ✅ Valid                           │
│                                     │
│  Email: *                           │
│  [invalid-email_______________]     │
│  ❌ Invalid email format            │
│                                     │
│  [Save] [Cancel]                    │
└─────────────────────────────────────┘
```

## 🔔 Notification Types

### Success
```
┌─────────────────────────────────────┐
│ ✅ Operation completed successfully! │
└─────────────────────────────────────┘
```

### Error
```
┌─────────────────────────────────────┐
│ ❌ An error occurred. Please retry.  │
└─────────────────────────────────────┘
```

### Warning
```
┌─────────────────────────────────────┐
│ ⚠️ Please review your input.         │
└─────────────────────────────────────┘
```

### Info
```
┌─────────────────────────────────────┐
│ ℹ️ Additional information here.      │
└─────────────────────────────────────┘
```

## 🎬 Animation Flow

### Page Load
```
1. Show loading spinner
2. Fetch data from database
3. Render page content
4. Fade in animation
```

### Form Submit
```
1. User clicks Save
2. Show loading state
3. Validate input
4. Send to server
5. Update database
6. Show success message
7. Redirect to list
```

### Delete Action
```
1. User clicks Delete
2. Show confirmation (optional)
3. Send delete request
4. Remove from database
5. Update UI
6. Show success message
```

## 📊 Data Table View

```
┌────────────────────────────────────────────────────┐
│  [Search: ________] [Filter ▼] [+ Create New]     │
├────┬──────────────┬──────────────┬────────────────┤
│ ID │ Name         │ Created      │ Actions        │
├────┼──────────────┼──────────────┼────────────────┤
│ 1  │ Item One     │ 2026-02-17   │ [Edit][Delete] │
│ 2  │ Item Two     │ 2026-02-16   │ [Edit][Delete] │
│ 3  │ Item Three   │ 2026-02-15   │ [Edit][Delete] │
├────┴──────────────┴──────────────┴────────────────┤
│  Showing 1-3 of 3 entries         [< 1 2 3 >]     │
└────────────────────────────────────────────────────┘
```

## 🎯 Quick Action Buttons

```
[+ Create]  [✏️ Edit]  [🗑️ Delete]  [👁️ View]  [↻ Refresh]
```

## 🔐 Security Indicators

### Logged In
```
┌──────────────────────┐
│ 👤 admin             │
│ admin@example.com    │
│ ─────────────────    │
│ 👤 My Profile        │
│ 🚪 Sign Out          │
└──────────────────────┘
```

### Session Timeout
```
┌─────────────────────────────────────┐
│  ⏰ Session Expired                 │
│  Please login again to continue     │
│  [Go to Login]                      │
└─────────────────────────────────────┘
```

This visual guide helps understand the user interface and navigation flow of the MOM System!
